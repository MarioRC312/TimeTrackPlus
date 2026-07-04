using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.DatosAcceso
{
    /// <summary>
    /// Única clase de todo el proyecto que "sabe" escribir SQL para la
    /// tabla Usuarios. La capa de Negocio no debería construir ningún
    /// SqlCommand directamente: siempre pasa por aquí.
    /// </summary>
    public class UsuarioRepositorio
    {
        internal UsuarioCredenciales ObtenerCredencialesPorEmail(string email)
        {
            const string sql = @"
                SELECT IdUsuario, Nombre, Apellidos, Email, ContrasenaHash, Salt, Rol
                FROM Usuarios
                WHERE Email = @Email";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                conexion.Open();
                using var lector = comando.ExecuteReader(CommandBehavior.SingleRow);

                if (!lector.Read())
                    return null;

                return new UsuarioCredenciales
                {
                    Usuario = new Usuario
                    {
                        IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario")),
                        Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                        Apellidos = lector.GetString(lector.GetOrdinal("Apellidos")),
                        Email = lector.GetString(lector.GetOrdinal("Email")),
                        Rol = lector.GetString(lector.GetOrdinal("Rol"))
                    },
                    Hash = lector["ContrasenaHash"] as string,
                    Salt = lector["Salt"] as string
                };
            }
            catch (SqlException ex)
            {
                // Traducimos el error técnico a una excepción de negocio
                // para que la capa de Presentación no tenga que saber nada
                // de SqlException.
                throw new AppException("No se ha podido conectar con la base de datos. Inténtalo de nuevo más tarde.", ex);
            }
        }
        /// <summary>True si ya existe un usuario con ese email (para evitar duplicados al crear uno nuevo).</summary>
        public bool ExisteEmail(string email)
        {
            const string sql = "SELECT COUNT(*) FROM Usuarios WHERE Email = @Email";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                conexion.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido comprobar el email.", ex);
            }
        }

        /// <summary>Crea un usuario nuevo con la contraseña ya hasheada (hash + salt).</summary>
        public void CrearUsuario(string nombre, string apellidos, string email, string hash, string salt, string rol)
        {
            const string sql = @"
                INSERT INTO Usuarios (Nombre, Apellidos, Email, ContrasenaHash, Salt, Rol)
                VALUES (@Nombre, @Apellidos, @Email, @ContrasenaHash, @Salt, @Rol)";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = nombre;
                comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 50).Value = apellidos;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                comando.Parameters.Add("@ContrasenaHash", SqlDbType.NVarChar, 255).Value = hash;
                comando.Parameters.Add("@Salt", SqlDbType.NVarChar, 255).Value = salt;
                comando.Parameters.Add("@Rol", SqlDbType.NVarChar, 20).Value = rol;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido crear el usuario.", ex);
            }
        }

        /// <summary>Todos los usuarios de la empresa, para el listado de Administración.</summary>
        public List<Usuario> ObtenerTodos()
        {
            const string sql = @"
                SELECT IdUsuario, Nombre, Apellidos, Email, Rol
                FROM Usuarios
                ORDER BY Rol, Nombre";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);

                conexion.Open();
                using var lector = comando.ExecuteReader();

                var lista = new List<Usuario>();
                while (lector.Read())
                {
                    lista.Add(new Usuario
                    {
                        IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario")),
                        Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                        Apellidos = lector.GetString(lector.GetOrdinal("Apellidos")),
                        Email = lector.GetString(lector.GetOrdinal("Email")),
                        Rol = lector.GetString(lector.GetOrdinal("Rol"))
                    });
                }

                return lista;
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido cargar el listado de usuarios.", ex);
            }
        }
        /// <summary>Guarda el código de recuperación y su fecha de caducidad (UTC).</summary>
        public void GuardarCodigoRecuperacion(int idUsuario, string codigo, DateTime expiracionUtc)
        {
            const string sql = @"
                UPDATE Usuarios
                SET CodigoRecuperacion = @Codigo, CodigoExpiracion = @Expiracion
                WHERE IdUsuario = @IdUsuario";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Codigo", SqlDbType.NVarChar, 10).Value = codigo;
                comando.Parameters.Add("@Expiracion", SqlDbType.DateTime2).Value = expiracionUtc;
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido generar el código de recuperación.", ex);
            }
        }

        /// <summary>Código de recuperación vigente para un email, o null si el email no existe.</summary>
        public (int IdUsuario, string NombreCompleto, string Codigo, DateTime? Expiracion)? ObtenerCodigoRecuperacionPorEmail(string email)
        {
            const string sql = @"
                SELECT IdUsuario, Nombre, Apellidos, CodigoRecuperacion, CodigoExpiracion
                FROM Usuarios
                WHERE Email = @Email";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                conexion.Open();
                using var lector = comando.ExecuteReader(CommandBehavior.SingleRow);

                if (!lector.Read())
                    return null;

                string nombreCompleto =
                    $"{lector.GetString(lector.GetOrdinal("Nombre"))} {lector.GetString(lector.GetOrdinal("Apellidos"))}";
                string codigo = lector.IsDBNull(lector.GetOrdinal("CodigoRecuperacion"))
                    ? null
                    : lector.GetString(lector.GetOrdinal("CodigoRecuperacion"));
                DateTime? expiracion = lector.IsDBNull(lector.GetOrdinal("CodigoExpiracion"))
                    ? null
                    : lector.GetDateTime(lector.GetOrdinal("CodigoExpiracion"));

                return (lector.GetInt32(lector.GetOrdinal("IdUsuario")), nombreCompleto, codigo, expiracion);
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido comprobar el código de recuperación.", ex);
            }
        }

        /// <summary>Actualiza la contraseña (hash + salt) de un usuario.</summary>
        public void ActualizarContrasena(int idUsuario, string hash, string salt)
        {
            const string sql = "UPDATE Usuarios SET ContrasenaHash = @Hash, Salt = @Salt WHERE IdUsuario = @IdUsuario";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = hash;
                comando.Parameters.Add("@Salt", SqlDbType.NVarChar, 255).Value = salt;
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido actualizar la contraseña.", ex);
            }
        }

        /// <summary>Borra el código de recuperación una vez usado (o para invalidarlo).</summary>
        public void LimpiarCodigoRecuperacion(int idUsuario)
        {
            const string sql = "UPDATE Usuarios SET CodigoRecuperacion = NULL, CodigoExpiracion = NULL WHERE IdUsuario = @IdUsuario";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido limpiar el código de recuperación.", ex);
            }
        }
        /// <summary>
        /// Borra un usuario. Ojo: por las claves foráneas ON DELETE CASCADE
        /// de Fichajes y Vacaciones, esto borra también todo su historial.
        /// </summary>
        public void EliminarUsuario(int idUsuario)
        {
            const string sql = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario";

            try
            {
                using var conexion = ConexionBD.ObtenerConexion();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new AppException("No se ha podido eliminar el usuario.", ex);
            }
        }
    }
}
