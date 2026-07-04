using System.Collections.Generic;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.Negocio
{
    /// <summary>Foto de la situación de vacaciones de un usuario, lista para pintar.</summary>
    public class ResumenVacaciones
    {
        public int DiasDisponibles { get; set; }
        public List<Vacacion> MisSolicitudes { get; set; } = new List<Vacacion>();
    }
}
