using System;

namespace TimeTrackPlus.Negocio
{
    /// <summary>
    /// Foto del estado actual de la jornada de un usuario, ya lista para
    /// que la capa de Presentación la pinte sin tener que saber nada de SQL.
    /// </summary>
    public class EstadoFichaje
    {
        public bool JornadaAbierta { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }

        /// <summary>True si el último fichaje se cerró automáticamente por superar el límite de horas.</summary>
        public bool SeCerroAutomaticamente { get; set; }
    }
}
