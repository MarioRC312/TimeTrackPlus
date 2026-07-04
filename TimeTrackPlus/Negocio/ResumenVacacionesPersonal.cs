namespace TimeTrackPlus.Negocio
{
    /// <summary>Desglose personal de días de vacaciones, para el gráfico de Estadísticas.</summary>
    public class ResumenVacacionesPersonal
    {
        public int DiasDisponibles { get; set; }
        public int DiasUsados { get; set; }
        public int DiasPendientes { get; set; }
        public int DiasDenegados { get; set; }
    }
}
