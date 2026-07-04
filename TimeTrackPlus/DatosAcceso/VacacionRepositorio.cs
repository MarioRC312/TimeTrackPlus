using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.DatosAcceso
{
    /// <summary>Única clase que sabe escribir SQL contra la tabla Vacaciones.</summary>
    public class VacacionRepositorio
    {
        public void Insertar(int idUsuario, DateTime fechaInicio, DateTime fechaFin)
        {
            const string sql = @"
                INSERT INTO Vacaciones (IdUsuario, FechaInicio, FechaFin, Estado)
                VALUES (@IdUsuario, @FechaInicio, @FechaFin, 'Pendiente')";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                comando.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
                comando.Parameters.Add("@FechaFin", SqlDbType.Date).Value = fechaFin.Date;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido registrar tu solicitud de vacaciones.", ex);
            }
        }

        /// <summary>Todas las solicitudes de un usuario, más reciente primero.</summary>
        public List<Vacacion> ObtenerPorUsuario(int idUsuario)
        {
            const string sql = @"
                SELECT IdVacacion, IdUsuario, FechaInicio, FechaFin, Estado
                FROM Vacaciones
                WHERE IdUsuario = @IdUsuario
                ORDER BY FechaInicio DESC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<Vacacion>();
                while (lector.Read())
                    lista.Add(MapearVacacion(lector));

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido cargar tu historial de vacaciones.", ex);
            }
        }

        /// <summary>
        /// Solicitudes en estado Pendiente hechas por usuarios de un rol
        /// concreto (p.ej. "Empleado" para que las vea un Resp, o "Resp"
        /// para que las vea el Admin).
        /// </summary>
        public List<Vacacion> ObtenerPendientesPorRolSolicitante(string rolSolicitante)
        {
            const string sql = @"
                SELECT v.IdVacacion, v.IdUsuario, v.FechaInicio, v.FechaFin, v.Estado,
                       u.Nombre, u.Apellidos
                FROM Vacaciones v
                INNER JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
                WHERE v.Estado = 'Pendiente' AND u.Rol = @Rol
                ORDER BY v.FechaInicio ASC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Rol", SqlDbType.NVarChar, 20).Value = rolSolicitante;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<Vacacion>();
                while (lector.Read())
                {
                    var vacacion = MapearVacacion(lector);
                    vacacion.NombreSolicitante =
                        $"{lector.GetString(lector.GetOrdinal("Nombre"))} {lector.GetString(lector.GetOrdinal("Apellidos"))}";
                    lista.Add(vacacion);
                }

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se han podido cargar las solicitudes pendientes.", ex);
            }
        }

        public void ActualizarEstado(int idVacacion, string nuevoEstado)
        {
            const string sql = "UPDATE Vacaciones SET Estado = @Estado WHERE IdVacacion = @IdVacacion";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = nuevoEstado;
                comando.Parameters.Add("@IdVacacion", SqlDbType.Int).Value = idVacacion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido actualizar la solicitud.", ex);
            }
        }

        /// <summary>
        /// Días ya solicitados (Pendientes + Aprobados) por el usuario en un
        /// año concreto, para descontarlos de sus 20 días anuales.
        /// </summary>
        public int ObtenerDiasComprometidos(int idUsuario, int anio)
        {
            const string sql = @"
                SELECT ISNULL(SUM(DATEDIFF(DAY, FechaInicio, FechaFin) + 1), 0)
                FROM Vacaciones
                WHERE IdUsuario = @IdUsuario
                  AND YEAR(FechaInicio) = @Anio
                  AND Estado IN ('Pendiente', 'Aprobada')";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                comando.Parameters.Add("@Anio", SqlDbType.Int).Value = anio;

                conexion.Open();
                return (int)comando.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido calcular tus días disponibles.", ex);
            }
        }

        /// <summary>Número de solicitudes de toda la empresa en cada estado, para el resumen del Admin.</summary>
        public Dictionary<string, int> ObtenerConteoPorEstado()
        {
            const string sql = "SELECT Estado, COUNT(*) FROM Vacaciones GROUP BY Estado";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var conteo = new Dictionary<string, int>();
                while (lector.Read())
                    conteo[lector.GetString(0)] = lector.GetInt32(1);

                return conteo;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido calcular el resumen de vacaciones.", ex);
            }
        }

        /// <summary>Últimas solicitudes de toda la empresa (cualquier estado), para el listado del Admin.</summary>
        public List<Vacacion> ObtenerRecientesEmpresa(int cantidad = 20)
        {
            const string sql = @"
                SELECT TOP (@Cantidad) v.IdVacacion, v.IdUsuario, v.FechaInicio, v.FechaFin, v.Estado,
                       u.Nombre, u.Apellidos
                FROM Vacaciones v
                INNER JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
                ORDER BY v.IdVacacion DESC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantidad;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<Vacacion>();
                while (lector.Read())
                {
                    var vacacion = MapearVacacion(lector);
                    vacacion.NombreSolicitante =
                        $"{lector.GetString(lector.GetOrdinal("Nombre"))} {lector.GetString(lector.GetOrdinal("Apellidos"))}";
                    lista.Add(vacacion);
                }

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se han podido cargar las solicitudes de la empresa.", ex);
            }
        }

        private static Vacacion MapearVacacion(SqlDataReader lector)
        {
            return new Vacacion
            {
                IdVacacion = lector.GetInt32(lector.GetOrdinal("IdVacacion")),
                IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario")),
                FechaInicio = lector.GetDateTime(lector.GetOrdinal("FechaInicio")),
                FechaFin = lector.GetDateTime(lector.GetOrdinal("FechaFin")),
                Estado = lector.GetString(lector.GetOrdinal("Estado"))
            };
        }
    }
}
