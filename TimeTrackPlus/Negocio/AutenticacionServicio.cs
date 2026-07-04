using TimeTrackPlus.Comun;
using TimeTrackPlus.DatosAcceso;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio.Seguridad;

namespace TimeTrackPlus.Negocio
{
    /// <summary>
    /// Reglas de negocio del login. La capa de Presentación (FrmLogin)
    /// solo llama a Login(...) y captura AppException; no sabe nada de
    /// SQL ni de cómo se comprueban las contraseñas.
    /// </summary>
    public class AutenticacionServicio
    {
        private readonly UsuarioRepositorio _repositorio = new UsuarioRepositorio();

        public Usuario Login(string email, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(contrasena))
                throw new AppException("Debes introducir email y contraseña.");

            var credenciales = _repositorio.ObtenerCredencialesPorEmail(email.Trim());

            if (credenciales == null || !ContrasenaEsValida(contrasena, credenciales))
                throw new AppException("Usuario o contraseña incorrectos.");

            return credenciales.Usuario;
        }

        private static bool ContrasenaEsValida(string contrasenaPlana, UsuarioCredenciales credenciales)
        {
            // Compatibilidad temporal: los usuarios de prueba del script
            // inicial (admin@timetrack.com, carlos@empresa.com...) tienen
            // la contraseña en texto plano porque no tienen Salt.
            // En cuanto migres esos registros a hash+salt, este "if" ya
            // no hará falta y se puede eliminar.
            if (string.IsNullOrEmpty(credenciales.Salt))
                return credenciales.Hash == contrasenaPlana;

            return PasswordHelper.Verificar(contrasenaPlana, credenciales.Hash, credenciales.Salt);
        }
    }
}
