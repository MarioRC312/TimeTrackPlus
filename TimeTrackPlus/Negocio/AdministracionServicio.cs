using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TimeTrackPlus.Comun;
using TimeTrackPlus.DatosAcceso;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio.Seguridad;

namespace TimeTrackPlus.Negocio
{
    /// <summary>
    /// Reglas de negocio para la gestión de usuarios (solo Admin): crear
    /// empleados/responsables nuevos con la contraseña ya hasheada.
    /// </summary>
    public class AdministracionServicio
    {
        private static readonly Regex FormatoEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private readonly UsuarioRepositorio _repositorio = new UsuarioRepositorio();

        /// <summary>
        /// Plantilla gestionable desde esta pantalla: no incluye al Admin,
        /// porque un Admin no se crea ni se elimina desde aquí.
        /// </summary>
        public List<Usuario> ObtenerUsuarios() =>
            _repositorio.ObtenerTodos().Where(u => u.Rol != "Admin").ToList();

        public void CrearUsuario(string nombre, string apellidos, string email, string contrasena, string rol)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellidos))
                throw new AppException("El nombre y los apellidos son obligatorios.");

            if (string.IsNullOrWhiteSpace(email) || !FormatoEmail.IsMatch(email.Trim()))
                throw new AppException("Introduce un email válido.");

            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 6)
                throw new AppException("La contraseña debe tener al menos 6 caracteres.");

            // Por seguridad, desde este formulario solo se crean Empleados o
            // Responsables. Un segundo Admin, si hiciera falta, se crearía
            // directamente en la base de datos.
            if (rol != "Empleado" && rol != "Resp")
                throw new AppException("El rol debe ser Empleado o Resp.");

            if (_repositorio.ExisteEmail(email.Trim()))
                throw new AppException("Ya existe un usuario con ese email.");

            var (hash, salt) = PasswordHelper.CrearHash(contrasena);
            _repositorio.CrearUsuario(nombre.Trim(), apellidos.Trim(), email.Trim(), hash, salt, rol);
        }

        /// <summary>
        /// Elimina un usuario. No se puede eliminar un Admin desde aquí
        /// (se gestionaría directamente en la BD si hiciera falta), ni el
        /// Admin puede eliminarse a sí mismo.
        /// </summary>
        public void EliminarUsuario(Usuario usuarioActual, int idUsuarioAEliminar, string rolAEliminar)
        {
            if (idUsuarioAEliminar == usuarioActual.IdUsuario)
                throw new AppException("No puedes eliminarte a ti mismo.");

            if (rolAEliminar == "Admin")
                throw new AppException("No se puede eliminar a un administrador desde aquí.");

            _repositorio.EliminarUsuario(idUsuarioAEliminar);
        }
    }
}
