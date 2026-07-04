using System;

namespace TimeTrackPlus.Modelos
{
    /// <summary>Representa una fila de la tabla Vacaciones.</summary>
    public class Vacacion
    {
        public int IdVacacion { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        /// <summary>Pendiente, Aprobada o Denegada.</summary>
        public string Estado { get; set; }

        /// <summary>
        /// Nombre completo de quien solicitó las vacaciones. Solo se rellena
        /// en los listados de aprobación (Resp/Admin); en "Mis solicitudes"
        /// queda a null porque ya sabes que eres tú.
        /// </summary>
        public string NombreSolicitante { get; set; }

        public int DiasSolicitados => (FechaFin.Date - FechaInicio.Date).Days + 1;
    }
}
