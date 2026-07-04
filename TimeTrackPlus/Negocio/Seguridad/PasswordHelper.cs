using System;
using System.Security.Cryptography;

namespace TimeTrackPlus.Negocio.Seguridad
{
    /// <summary>
    /// Encapsula el hashing de contraseñas con PBKDF2 (Rfc2898DeriveBytes).
    /// No depende de ningún paquete NuGet externo: todo viene en el propio
    /// .NET, así que no necesitas instalar nada para usar esta clase.
    /// </summary>
    public static class PasswordHelper
    {
        private const int TamanoSaltBytes = 16;
        private const int TamanoHashBytes = 32;
        private const int Iteraciones = 100_000;

        /// <summary>
        /// Genera un hash y un salt nuevos para una contraseña en claro.
        /// Se usa al crear un usuario nuevo desde Administración.
        /// </summary>
        public static (string Hash, string Salt) CrearHash(string contrasenaPlana)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(TamanoSaltBytes);
            byte[] hash = CalcularHash(contrasenaPlana, salt);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        /// <summary>
        /// Comprueba si una contraseña en claro coincide con el hash y salt
        /// guardados en BD.
        /// </summary>
        public static bool Verificar(string contrasenaPlana, string hashGuardadoBase64, string saltGuardadoBase64)
        {
            byte[] salt = Convert.FromBase64String(saltGuardadoBase64);
            byte[] hashCalculado = CalcularHash(contrasenaPlana, salt);
            byte[] hashGuardado = Convert.FromBase64String(hashGuardadoBase64);

            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashGuardado);
        }

        private static byte[] CalcularHash(string contrasena, byte[] salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(TamanoHashBytes);
        }
    }
}
