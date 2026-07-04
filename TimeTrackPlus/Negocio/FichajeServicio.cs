using System;
using System.Collections.Generic;
using TimeTrackPlus.DatosAcceso;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.Negocio
{
    /// <summary>
    /// Reglas de negocio del fichaje: decide si un clic en el botón es una
    /// entrada o una salida, y aplica el cierre automático de jornada.
    /// La capa de Presentación solo llama a ObtenerEstadoActual y Fichar.
    /// </summary>
    public class FichajeServicio
    {
        private const int LimiteHorasJornada = 12;

        private readonly FichajeRepositorio _repositorio = new FichajeRepositorio();

        /// <summary>
        /// Comprueba primero si hay alguna jornada abierta que ya supere el
        /// límite de horas (y la cierra sola) y después devuelve el estado
        /// real para pintar en pantalla.
        /// </summary>
        public EstadoFichaje ObtenerEstadoActual(int idUsuario)
        {
            bool seCerroAutomaticamente = CerrarSiHaExpirado(idUsuario);

            var abierto = _repositorio.ObtenerFichajeAbierto(idUsuario);

            if (abierto == null)
            {
                return new EstadoFichaje
                {
                    JornadaAbierta = false,
                    SeCerroAutomaticamente = seCerroAutomaticamente
                };
            }

            return new EstadoFichaje
            {
                JornadaAbierta = true,
                Fecha = abierto.Fecha,
                HoraEntrada = abierto.HoraEntrada,
                SeCerroAutomaticamente = false
            };
        }

        /// <summary>
        /// Un único método para el botón: si no hay jornada abierta, ficha
        /// entrada; si ya la hay, ficha salida. Devuelve el estado resultante.
        /// </summary>
        public EstadoFichaje Fichar(int idUsuario)
        {
            CerrarSiHaExpirado(idUsuario);

            var abierto = _repositorio.ObtenerFichajeAbierto(idUsuario);
            var ahora = DateTime.Now;

            if (abierto == null)
            {
                _repositorio.InsertarEntrada(idUsuario, ahora.Date, ahora.TimeOfDay);
            }
            else
            {
                var horasTrabajadas = CalcularHoras(abierto.HoraEntrada, ahora.TimeOfDay);
                _repositorio.RegistrarSalida(abierto.IdFichaje, ahora.TimeOfDay, horasTrabajadas, cierreAutomatico: false);
            }

            return ObtenerEstadoActual(idUsuario);
        }

        /// <summary>Últimos fichajes del usuario para mostrar en el historial.</summary>
        public List<Fichaje> ObtenerUltimosFichajes(int idUsuario, int cantidad = 15)
        {
            return _repositorio.ObtenerUltimos(idUsuario, cantidad);
        }

        /// <summary>
        /// Horas trabajadas agrupadas por semana ISO, para el gráfico
        /// personal de Estadísticas. Solo aparecen semanas con fichajes;
        /// no se rellenan huecos con 0.
        /// </summary>
        public List<HorasSemana> ObtenerHorasSemanales(int idUsuario, int semanas = 8)
        {
            var desde = DateTime.Today.AddDays(-7 * semanas);
            var dias = _repositorio.ObtenerHorasCerradas(idUsuario, desde);

            var agrupado = new List<HorasSemana>();
            foreach (var (fecha, horas) in dias)
            {
                int semanaIso = System.Globalization.ISOWeek.GetWeekOfYear(fecha);
                var existente = agrupado.Find(h => h.Etiqueta == $"Sem {semanaIso}");

                if (existente != null)
                    existente.TotalHoras += horas;
                else
                    agrupado.Add(new HorasSemana { Etiqueta = $"Sem {semanaIso}", TotalHoras = horas });
            }

            return agrupado;
        }

        /// <summary>Ranking de horas trabajadas por empleado en el mes actual (para el Admin).</summary>
        public List<RankingEmpleado> ObtenerRankingHorasDelMes()
        {
            var desde = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var hasta = desde.AddMonths(1).AddDays(-1);

            var datos = _repositorio.ObtenerHorasPorEmpleado(desde, hasta);
            var lista = new List<RankingEmpleado>();
            foreach (var (nombre, total) in datos)
                lista.Add(new RankingEmpleado { NombreCompleto = nombre, TotalHoras = total });

            return lista;
        }

        /// <summary>Jornadas cerradas automáticamente por superar las 12h en los últimos N días (para el Admin).</summary>
        public List<Fichaje> ObtenerCierresAutomaticosRecientes(int dias = 30)
        {
            return _repositorio.ObtenerCierresAutomaticosRecientes(DateTime.Today.AddDays(-dias));
        }

        /// <summary>
        /// Si el usuario tiene una jornada abierta desde hace más de
        /// <see cref="LimiteHorasJornada"/> horas, la cierra automáticamente
        /// dejando fijadas 12h trabajadas. Devuelve true si ha cerrado algo.
        /// </summary>
        private bool CerrarSiHaExpirado(int idUsuario)
        {
            var abierto = _repositorio.ObtenerFichajeAbierto(idUsuario);
            if (abierto == null) return false;

            var momentoEntrada = abierto.Fecha.Date + abierto.HoraEntrada;
            if (DateTime.Now - momentoEntrada < TimeSpan.FromHours(LimiteHorasJornada))
                return false;

            // Nota: la tabla Fichajes solo tiene una columna Fecha (sin fecha
            // de salida), así que si el cierre cae al día siguiente no se
            // puede representar una hora >= 24:00:00 en la columna TIME.
            // Se deja fijado el máximo representable del mismo día.
            var horaSalida = abierto.HoraEntrada + TimeSpan.FromHours(LimiteHorasJornada);
            if (horaSalida >= TimeSpan.FromHours(24))
                horaSalida = new TimeSpan(23, 59, 59);

            _repositorio.RegistrarSalida(abierto.IdFichaje, horaSalida, LimiteHorasJornada, cierreAutomatico: true);
            return true;
        }

        private static decimal CalcularHoras(TimeSpan horaEntrada, TimeSpan horaSalida)
        {
            var diferencia = horaSalida - horaEntrada;

            // Si se ficha pasada la medianoche del día de entrada.
            if (diferencia < TimeSpan.Zero)
                diferencia = diferencia.Add(TimeSpan.FromHours(24));

            var horas = Math.Round((decimal)diferencia.TotalHours, 2);
            return Math.Min(horas, LimiteHorasJornada);
        }
    }
}
