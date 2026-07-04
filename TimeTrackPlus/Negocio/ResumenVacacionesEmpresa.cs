using System.Collections.Generic;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.Negocio
{
    /// <summary>Resumen de vacaciones de toda la empresa, para Estadísticas del Admin.</summary>
    public class ResumenVacacionesEmpresa
    {
        public int Pendientes { get; set; }
        public int Aprobadas { get; set; }
        public int Denegadas { get; set; }
        public List<Vacacion> Recientes { get; set; } = new List<Vacacion>();
    }
}
