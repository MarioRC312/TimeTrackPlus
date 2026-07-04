namespace TimeTrackPlus.Modelos
{
    /// <summary>
    /// DTO de uso interno (DatosAcceso -> Negocio) que transporta el hash
    /// y el salt junto con los datos del usuario. Nunca debe llegar a la
    /// capa de Presentación.
    /// </summary>
    internal class UsuarioCredenciales
    {
        public Usuario Usuario { get; set; }
        public string Hash { get; set; }
        public string Salt { get; set; }
    }
}
