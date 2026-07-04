using System;
using System.Collections.Generic;
using TimeTrackPlus.Comun;
using TimeTrackPlus.DatosAcceso;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.Negocio
{
    /// <summary>
    /// Reglas de negocio de vacaciones:
    /// - Empleado y Resp pueden solicitar; Admin no.
    /// - Las solicitudes de un Empleado las aprueba/deniega un Resp.
    /// - Las solicitudes de un Resp las aprueba/deniega un Admin.
    /// - Cada usuario dispone de 20 días al año.
    /// </summary>
    public class VacacionServicio
    {
        private const int DiasAnualesPorDefecto = 20;

        private readonly VacacionRepositorio _repositorio = new VacacionRepositorio();

        public ResumenVacaciones ObtenerResumen(int idUsuario)
        {
            var solicitudes = _repositorio.ObtenerPorUsuario(idUsuario);
            var comprometidos = _repositorio.ObtenerDiasComprometidos(idUsuario, DateTime.Today.Year);

            return new ResumenVacaciones
            {
                DiasDisponibles = Math.Max(0, DiasAnualesPorDefecto - comprometidos),
                MisSolicitudes = solicitudes
            };
        }

        public void SolicitarVacaciones(Usuario usuario, DateTime fechaInicio, DateTime fechaFin)
        {
            if (usuario.EsAdmin)
                throw new AppException("Los administradores no pueden solicitar vacaciones.");

            if (fechaFin.Date < fechaInicio.Date)
                throw new AppException("La fecha de fin no puede ser anterior a la fecha de inicio.");

            if (fechaInicio.Date < DateTime.Today)
                throw new AppException("No puedes solicitar vacaciones en fechas pasadas.");

            int diasSolicitados = (fechaFin.Date - fechaInicio.Date).Days + 1;
            int comprometidos = _repositorio.ObtenerDiasComprometidos(usuario.IdUsuario, fechaInicio.Year);

            if (comprometidos + diasSolicitados > DiasAnualesPorDefecto)
            {
                int disponibles = Math.Max(0, DiasAnualesPorDefecto - comprometidos);
                throw new AppException(
                    $"No tienes suficientes días disponibles: has pedido {diasSolicitados} y solo te quedan {disponibles}.");
            }

            _repositorio.Insertar(usuario.IdUsuario, fechaInicio, fechaFin);
        }

        /// <summary>
        /// Solicitudes que le tocan aprobar al usuario actual según su rol.
        /// Un Empleado no aprueba nada.
        /// </summary>
        public List<Vacacion> ObtenerPendientesParaAprobar(Usuario usuarioActual)
        {
            return usuarioActual.Rol switch
            {
                "Resp" => _repositorio.ObtenerPendientesPorRolSolicitante("Empleado"),
                "Admin" => _repositorio.ObtenerPendientesPorRolSolicitante("Resp"),
                _ => new List<Vacacion>()
            };
        }

        public void AprobarSolicitud(int idVacacion) => _repositorio.ActualizarEstado(idVacacion, "Aprobada");

        public void DenegarSolicitud(int idVacacion) => _repositorio.ActualizarEstado(idVacacion, "Denegada");

        /// <summary>Resumen personal (usados/pendientes/denegados/disponibles) para el gráfico de Estadísticas.</summary>
        public ResumenVacacionesPersonal ObtenerResumenPersonalEstadistica(int idUsuario)
        {
            var resumen = ObtenerResumen(idUsuario);

            int usados = 0, pendientes = 0, denegados = 0;
            foreach (var v in resumen.MisSolicitudes)
            {
                switch (v.Estado)
                {
                    case "Aprobada": usados += v.DiasSolicitados; break;
                    case "Pendiente": pendientes += v.DiasSolicitados; break;
                    case "Denegada": denegados += v.DiasSolicitados; break;
                }
            }

            return new ResumenVacacionesPersonal
            {
                DiasDisponibles = resumen.DiasDisponibles,
                DiasUsados = usados,
                DiasPendientes = pendientes,
                DiasDenegados = denegados
            };
        }

        /// <summary>Resumen de toda la empresa (conteos + últimas solicitudes) para el Admin.</summary>
        public ResumenVacacionesEmpresa ObtenerResumenEmpresa()
        {
            var conteo = _repositorio.ObtenerConteoPorEstado();

            return new ResumenVacacionesEmpresa
            {
                Pendientes = conteo.GetValueOrDefault("Pendiente"),
                Aprobadas = conteo.GetValueOrDefault("Aprobada"),
                Denegadas = conteo.GetValueOrDefault("Denegada"),
                Recientes = _repositorio.ObtenerRecientesEmpresa()
            };
        }
    }
}
