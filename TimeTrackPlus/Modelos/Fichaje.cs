using System;

namespace TimeTrackPlus.Modelos
{
    /// <summary>
    /// Representa una fila de la tabla Fichajes. HoraSalida y
    /// HorasTrabajadas son null mientras la jornada sigue abierta.
    /// </summary>
    public class Fichaje
    {
        public int IdFichaje { get; set; }
        public int IdUsuario { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan? HoraSalida { get; set; }
        public decimal? HorasTrabajadas { get; set; }

        /// <summary>True si el sistema cerró la jornada solo al superar las 12h.</summary>
        public bool CierreAutomatico { get; set; }

        /// <summary>
        /// Nombre completo del usuario. Solo se rellena en los listados de
        /// Administración/Estadísticas donde se ven fichajes de otra gente.
        /// </summary>
        public string NombreUsuario { get; set; }

        public bool EstaAbierto => HoraSalida == null;
    }
}
