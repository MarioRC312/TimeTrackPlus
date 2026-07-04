using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Panel de Estadísticas. Empleado y Resp ven sus propias métricas
    /// (horas semanales + resumen de vacaciones); el Admin ve las de toda
    /// la empresa (ranking de horas y vacaciones de la empresa, lado a
    /// lado, más los cierres automáticos por superar las 12h debajo).
    /// Todas las tablas comparten la misma cabecera gris/blanca en
    /// negrita (OwnerDraw), igual que en Mis fichajes y Mis vacaciones.
    /// </summary>
    public partial class UcEstadisticas : UserControl
    {
        private static readonly Color ColorCabecera = Color.FromArgb(90, 90, 90);
        private static readonly Color ColorAprobada = Color.FromArgb(20, 130, 20);
        private static readonly Color ColorPendiente = Color.FromArgb(204, 153, 0);
        private static readonly Color ColorDenegada = Color.FromArgb(180, 30, 30);

        private readonly Usuario _usuarioActual;
        private readonly FichajeServicio _fichajeServicio = new FichajeServicio();
        private readonly VacacionServicio _vacacionServicio = new VacacionServicio();

        public UcEstadisticas(Usuario usuarioActual)
        {
            _usuarioActual = usuarioActual;
            InitializeComponent();

            pnlPersonal.Visible = !_usuarioActual.EsAdmin;
            pnlEmpresa.Visible = _usuarioActual.EsAdmin;

            Load += (s, e) =>
            {
                if (!_usuarioActual.EsAdmin) CargarDatosPersonales();
                else CargarDatosEmpresa();
            };
        }

        private void CargarDatosPersonales()
        {
            try
            {
                var horas = _fichajeServicio.ObtenerHorasSemanales(_usuarioActual.IdUsuario);
                PintarGraficoBarras(pnlChartHoras, "Horas",
                    horas.Select(h => (h.Etiqueta, h.TotalHoras)).ToList());

                var vac = _vacacionServicio.ObtenerResumenPersonalEstadistica(_usuarioActual.IdUsuario);
                lvResumenVacaciones.Items.Clear();
                var item = new ListViewItem(vac.DiasDisponibles.ToString());
                item.SubItems.Add(vac.DiasUsados.ToString());
                item.SubItems.Add(vac.DiasPendientes.ToString());
                item.SubItems.Add(vac.DiasDenegados.ToString());
                lvResumenVacaciones.Items.Add(item);

                AjustarUltimaColumna(lvResumenVacaciones, colVacDenegados,
                    colVacDisponibles, colVacUsados, colVacPendientes);
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se han podido cargar tus estadísticas",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarDatosEmpresa()
        {
            try
            {
                // Ranking de horas por empleado (mes actual)
                var ranking = _fichajeServicio.ObtenerRankingHorasDelMes();
                PintarGraficoBarras(pnlChartRanking, "Horas",
                    ranking.Take(10).Select(r => (r.NombreCompleto, r.TotalHoras)).ToList());

                lvRanking.Items.Clear();
                foreach (var r in ranking)
                {
                    var item = new ListViewItem(r.NombreCompleto);
                    item.SubItems.Add(r.TotalHoras.ToString("0.00"));
                    lvRanking.Items.Add(item);
                }
                AjustarUltimaColumna(lvRanking, colRankHoras, colRankEmpleado);

                // Vacaciones de toda la empresa (son recuentos: eje en números enteros)
                var vacEmpresa = _vacacionServicio.ObtenerResumenEmpresa();
                PintarGraficoBarras(pnlChartVacEmpresa, "Solicitudes", new()
                {
                    ("Pendientes", vacEmpresa.Pendientes),
                    ("Aprobadas", vacEmpresa.Aprobadas),
                    ("Denegadas", vacEmpresa.Denegadas)
                }, esConteoEntero: true);

                lvVacEmpresaRecientes.Items.Clear();
                foreach (var v in vacEmpresa.Recientes)
                {
                    var item = new ListViewItem(v.NombreSolicitante);
                    item.SubItems.Add(v.FechaInicio.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(v.FechaFin.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(v.Estado);
                    lvVacEmpresaRecientes.Items.Add(item);
                }
                AjustarUltimaColumna(lvVacEmpresaRecientes, colVacEmpEstado,
                    colVacEmpSolicitante, colVacEmpInicio, colVacEmpFin);

                // Cierres automáticos (posible uso indebido del fichaje)
                var cierres = _fichajeServicio.ObtenerCierresAutomaticosRecientes();
                lvCierresAutomaticos.Items.Clear();
                foreach (var f in cierres)
                {
                    var item = new ListViewItem(f.NombreUsuario) { ForeColor = ColorDenegada };
                    item.SubItems.Add(f.Fecha.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(f.HoraEntrada.ToString(@"hh\:mm"));
                    item.SubItems.Add(f.HoraSalida?.ToString(@"hh\:mm") ?? "—");
                    lvCierresAutomaticos.Items.Add(item);
                }
                AjustarUltimaColumna(lvCierresAutomaticos, colCierreSalida,
                    colCierreEmpleado, colCierreFecha, colCierreEntrada);

                lblCierresTitulo.Text = cierres.Count == 0
                    ? "Cierres automáticos por superar las 12h (últimos 30 días): ninguno"
                    : $"Cierres automáticos por superar las 12h (últimos 30 días): {cierres.Count}";
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se han podido cargar las estadísticas de la empresa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ListView_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            var lv = (ListView)sender;
            using var fondo = new SolidBrush(ColorCabecera);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            using var fuenteNegrita = new Font(lv.Font, FontStyle.Bold);
            var bounds = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, fuenteNegrita, bounds, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void ListView_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            // Cada celda se pinta individualmente en DrawSubItem.
        }

        private void ListView_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            bool seleccionado = e.Item.Selected;
            var lv = (ListView)sender;

            using var fondo = new SolidBrush(seleccionado ? SystemColors.Highlight : Color.White);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            Color color;
            Font fuente = lv.Font;
            Font fuenteExtra = null;

            if (seleccionado)
            {
                color = SystemColors.HighlightText;
            }
            else if (lv == lvVacEmpresaRecientes && e.ColumnIndex == colVacEmpEstado.Index)
            {
                // Estado de las solicitudes de vacaciones de la empresa:
                // Aprobada en verde, Pendiente en ámbar, Denegada en rojo, negrita.
                color = ColorSegunEstado(e.SubItem.Text);
                fuenteExtra = new Font(lv.Font, FontStyle.Bold);
                fuente = fuenteExtra;
            }
            else
            {
                color = e.Item.ForeColor;
            }

            var bounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, fuente, bounds, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            fuenteExtra?.Dispose();
        }

        private static Color ColorSegunEstado(string estado) => estado switch
        {
            "Aprobada" => ColorAprobada,
            "Denegada" => ColorDenegada,
            _ => ColorPendiente // Pendiente
        };

        /// <summary>
        /// Hace que la última columna ocupe justo el ancho que quede libre
        /// en la tabla, para que no aparezca una franja vacía a la derecha.
        /// </summary>
        private static void AjustarUltimaColumna(ListView lv, ColumnHeader ultima, params ColumnHeader[] anteriores)
        {
            int usado = 0;
            foreach (var col in anteriores) usado += col.Width;

            int restante = lv.ClientSize.Width - usado;
            ultima.Width = Math.Max(restante, 80);
        }

        /// <summary>
        /// Crea (o reemplaza) un gráfico de barras simple dentro del panel
        /// indicado. Con <paramref name="esConteoEntero"/> a true (para
        /// gráficos de recuentos, como número de solicitudes), el eje Y se
        /// fuerza a mostrar solo números enteros en vez de decimales.
        /// </summary>
        private static void PintarGraficoBarras(Panel contenedor, string nombreSerie,
            List<(string Etiqueta, decimal Valor)> datos, bool esConteoEntero = false)
        {
            contenedor.Controls.Clear();

            var chart = new Chart { Dock = DockStyle.Fill };
            var area = new ChartArea("Area1");
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;

            if (esConteoEntero)
            {
                area.AxisY.Interval = 1;
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Minimum = 0;
            }
            else
            {
                area.AxisY.LabelStyle.Format = "0.##";
            }

            chart.ChartAreas.Add(area);

            var serie = new Series(nombreSerie)
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(60, 120, 200)
            };

            if (datos.Count == 0)
            {
                serie.Points.AddXY("Sin datos", 0);
            }
            else
            {
                foreach (var (etiqueta, valor) in datos)
                    serie.Points.AddXY(etiqueta, valor);
            }

            chart.Series.Add(serie);
            contenedor.Controls.Add(chart);
        }
    }
}
