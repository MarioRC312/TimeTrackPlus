namespace TimeTrackPlus.Negocio
{
    /// <summary>Total de horas trabajadas por un empleado en un periodo (para el ranking del Admin).</summary>
    public class RankingEmpleado
    {
        public string NombreCompleto { get; set; }
        public decimal TotalHoras { get; set; }
    }
}
