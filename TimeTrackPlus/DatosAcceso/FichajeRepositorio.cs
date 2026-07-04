using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.DatosAcceso
{
    /// <summary>
    /// Única clase que sabe escribir SQL contra la tabla Fichajes.
    /// La capa de Negocio decide CUÁNDO se llama a cada método;
    /// esta clase solo sabe CÓMO hacerlo.
    /// </summary>
    public class FichajeRepositorio
    {
        /// <summary>
        /// Devuelve la jornada abierta (HoraSalida IS NULL) más reciente
        /// del usuario, o null si no tiene ninguna en curso.
        /// </summary>
        public Fichaje ObtenerFichajeAbierto(int idUsuario)
        {
            const string sql = @"
                SELECT TOP 1 IdFichaje, IdUsuario, Fecha, HoraEntrada, HoraSalida, HorasTrabajadas, CierreAutomatico
                FROM Fichajes
                WHERE IdUsuario = @IdUsuario AND HoraSalida IS NULL
                ORDER BY Fecha DESC, HoraEntrada DESC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                using var lector = comando.ExecuteReader(CommandBehavior.SingleRow);

                return lector.Read() ? MapearFichaje(lector) : null;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido comprobar el estado de tu jornada.", ex);
            }
        }

        /// <summary>Inserta el fichaje de entrada y devuelve su Id.</summary>
        public int InsertarEntrada(int idUsuario, DateTime fecha, TimeSpan horaEntrada)
        {
            const string sql = @"
                INSERT INTO Fichajes (IdUsuario, Fecha, HoraEntrada)
                VALUES (@IdUsuario, @Fecha, @HoraEntrada);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha.Date;
                comando.Parameters.Add("@HoraEntrada", SqlDbType.Time).Value = horaEntrada;

                conexion.Open();
                return (int)comando.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido registrar tu entrada.", ex);
            }
        }

        /// <summary>Cierra un fichaje existente marcando su hora de salida.</summary>
        public void RegistrarSalida(int idFichaje, TimeSpan horaSalida, decimal horasTrabajadas, bool cierreAutomatico)
        {
            const string sql = @"
                UPDATE Fichajes
                SET HoraSalida = @HoraSalida, HorasTrabajadas = @HorasTrabajadas, CierreAutomatico = @CierreAutomatico
                WHERE IdFichaje = @IdFichaje";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@HoraSalida", SqlDbType.Time).Value = horaSalida;
                comando.Parameters.Add("@HorasTrabajadas", SqlDbType.Decimal).Value = horasTrabajadas;
                comando.Parameters["@HorasTrabajadas"].Precision = 5;
                comando.Parameters["@HorasTrabajadas"].Scale = 2;
                comando.Parameters.Add("@CierreAutomatico", SqlDbType.Bit).Value = cierreAutomatico;
                comando.Parameters.Add("@IdFichaje", SqlDbType.Int).Value = idFichaje;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido registrar tu salida.", ex);
            }
        }

        /// <summary>Últimos fichajes del usuario, más reciente primero.</summary>
        public List<Fichaje> ObtenerUltimos(int idUsuario, int cantidad = 15)
        {
            const string sql = @"
                SELECT TOP (@Cantidad) IdFichaje, IdUsuario, Fecha, HoraEntrada, HoraSalida, HorasTrabajadas, CierreAutomatico
                FROM Fichajes
                WHERE IdUsuario = @IdUsuario
                ORDER BY Fecha DESC, HoraEntrada DESC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantidad;
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<Fichaje>();
                while (lector.Read())
                    lista.Add(MapearFichaje(lector));

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido cargar tu historial de fichajes.", ex);
            }
        }

        /// <summary>
        /// Horas trabajadas por día en un rango de fechas, para que Negocio
        /// las agrupe por semana. Solo fichajes ya cerrados.
        /// </summary>
        public List<(DateTime Fecha, decimal Horas)> ObtenerHorasCerradas(int idUsuario, DateTime desde)
        {
            const string sql = @"
                SELECT Fecha, HorasTrabajadas
                FROM Fichajes
                WHERE IdUsuario = @IdUsuario AND Fecha >= @Desde AND HorasTrabajadas IS NOT NULL
                ORDER BY Fecha ASC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<(DateTime, decimal)>();
                while (lector.Read())
                    lista.Add((lector.GetDateTime(0), lector.GetDecimal(1)));

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se han podido calcular tus horas trabajadas.", ex);
            }
        }

        /// <summary>Total de horas trabajadas por cada empleado en un rango de fechas (para el ranking del Admin).</summary>
        public List<(string NombreCompleto, decimal TotalHoras)> ObtenerHorasPorEmpleado(DateTime desde, DateTime hasta)
        {
            const string sql = @"
                SELECT u.Nombre, u.Apellidos, SUM(f.HorasTrabajadas) AS Total
                FROM Fichajes f
                INNER JOIN Usuarios u ON u.IdUsuario = f.IdUsuario
                WHERE f.Fecha BETWEEN @Desde AND @Hasta AND f.HorasTrabajadas IS NOT NULL
                GROUP BY u.Nombre, u.Apellidos
                ORDER BY Total DESC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;
                comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta.Date;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<(string, decimal)>();
                while (lector.Read())
                    lista.Add(($"{lector.GetString(0)} {lector.GetString(1)}", lector.GetDecimal(2)));

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido calcular el ranking de horas.", ex);
            }
        }

        /// <summary>Jornadas que el sistema cerró solo por superar las 12h, más recientes primero.</summary>
        public List<Fichaje> ObtenerCierresAutomaticosRecientes(DateTime desde)
        {
            const string sql = @"
                SELECT f.IdFichaje, f.IdUsuario, f.Fecha, f.HoraEntrada, f.HoraSalida, f.HorasTrabajadas, f.CierreAutomatico,
                       u.Nombre, u.Apellidos
                FROM Fichajes f
                INNER JOIN Usuarios u ON u.IdUsuario = f.IdUsuario
                WHERE f.CierreAutomatico = 1 AND f.Fecha >= @Desde
                ORDER BY f.Fecha DESC";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<Fichaje>();
                while (lector.Read())
                {
                    var fichaje = MapearFichaje(lector);
                    fichaje.NombreUsuario =
                        $"{lector.GetString(lector.GetOrdinal("Nombre"))} {lector.GetString(lector.GetOrdinal("Apellidos"))}";
                    lista.Add(fichaje);
                }

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se han podido cargar los cierres automáticos.", ex);
            }
        }

        private static Fichaje MapearFichaje(SqlDataReader lector)
        {
            return new Fichaje
            {
                IdFichaje = lector.GetInt32(lector.GetOrdinal("IdFichaje")),
                IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario")),
                Fecha = lector.GetDateTime(lector.GetOrdinal("Fecha")),
                HoraEntrada = lector.GetTimeSpan(lector.GetOrdinal("HoraEntrada")),
                HoraSalida = lector.IsDBNull(lector.GetOrdinal("HoraSalida"))
                    ? null
                    : lector.GetTimeSpan(lector.GetOrdinal("HoraSalida")),
                HorasTrabajadas = lector.IsDBNull(lector.GetOrdinal("HorasTrabajadas"))
                    ? null
                    : lector.GetDecimal(lector.GetOrdinal("HorasTrabajadas")),
                CierreAutomatico = lector.GetBoolean(lector.GetOrdinal("CierreAutomatico"))
            };
        }
    }
}
