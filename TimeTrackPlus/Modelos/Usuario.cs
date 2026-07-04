namespace TimeTrackPlus.Modelos
{
    /// <summary>
    /// Representa a un usuario de la aplicación una vez autenticado.
    /// No contiene ningún dato sensible (hash, salt, etc.).
    /// </summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }

        /// <summary>Empleado, Resp o Admin</summary>
        public string Rol { get; set; }

        public string NombreCompleto => $"{Nombre} {Apellidos}";

        public bool EsAdmin => Rol == "Admin";
        public bool EsResponsable => Rol == "Resp" || Rol == "Admin";
    }
}
