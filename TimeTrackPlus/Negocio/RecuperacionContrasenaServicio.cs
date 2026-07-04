using System;
using System.Security.Cryptography;
using TimeTrackPlus.Comun;
using TimeTrackPlus.DatosAcceso;
using TimeTrackPlus.Negocio.Seguridad;

namespace TimeTrackPlus.Negocio
{
    /// <summary>
    /// Reglas de negocio para cambiar la contraseña mediante un código de
    /// un solo uso enviado por email (no un enlace, porque esto es una app
    /// de escritorio, no una web con servidor que reciba el clic).
    /// </summary>
    public class RecuperacionContrasenaServicio
    {
        private const int MinutosValidezCodigo = 15;

        private readonly UsuarioRepositorio _repositorio = new UsuarioRepositorio();

        /// <summary>
        /// Genera un código de 6 dígitos y lo envía por email. Si el email
        /// no existe, no hace nada (por seguridad, no se revela si un
        /// email está o no registrado).
        /// </summary>
        public void SolicitarCodigo(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new AppException("Introduce un email.");

            var datos = _repositorio.ObtenerCodigoRecuperacionPorEmail(email.Trim());
            if (datos == null)
                return;

            string codigo = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            var expiracion = DateTime.UtcNow.AddMinutes(MinutosValidezCodigo);

            _repositorio.GuardarCodigoRecuperacion(datos.Value.IdUsuario, codigo, expiracion);
            EmailHelper.EnviarCodigoRecuperacion(email.Trim(), datos.Value.NombreCompleto, codigo);
        }

        /// <summary>Valida el código y, si es correcto y no ha caducado, cambia la contraseña.</summary>
        public void ConfirmarCambio(string email, string codigo, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new AppException("Introduce el código que te hemos enviado por email.");

            if (string.IsNullOrWhiteSpace(nuevaContrasena) || nuevaContrasena.Length < 6)
                throw new AppException("La nueva contraseña debe tener al menos 6 caracteres.");

            var datos = _repositorio.ObtenerCodigoRecuperacionPorEmail(email.Trim());

            bool codigoValido = datos != null
                && datos.Value.Codigo != null
                && datos.Value.Codigo == codigo.Trim()
                && datos.Value.Expiracion != null
                && datos.Value.Expiracion > DateTime.UtcNow;

            if (!codigoValido)
                throw new AppException("El código no es válido o ha caducado. Solicita uno nuevo.");

            var (hash, salt) = PasswordHelper.CrearHash(nuevaContrasena);
            _repositorio.ActualizarContrasena(datos.Value.IdUsuario, hash, salt);
            _repositorio.LimpiarCodigoRecuperacion(datos.Value.IdUsuario);
        }
    }
}
