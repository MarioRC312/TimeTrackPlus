using System;
using System.Drawing;
using System.Windows.Forms;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Panel de fichaje: un botón que ficha entrada o salida según toque,
    /// el estado actual de la jornada y el historial de los últimos fichajes.
    /// La tabla se pinta a mano (OwnerDraw) para poder poner la cabecera en
    /// gris/blanco y las horas de entrada/salida en verde/rojo.
    /// </summary>
    public partial class UcFichaje : UserControl
    {
        private static readonly Color ColorCabecera = Color.FromArgb(90, 90, 90);
        private static readonly Color ColorEntrada = Color.FromArgb(20, 130, 20);
        private static readonly Color ColorSalida = Color.FromArgb(180, 30, 30);

        private readonly Usuario _usuarioActual;
        private readonly FichajeServicio _fichajeServicio = new FichajeServicio();

        public UcFichaje(Usuario usuarioActual)
        {
            _usuarioActual = usuarioActual;
            InitializeComponent();

            Load += UcFichaje_Load;
            lvHistorial.Resize += (s, e) => AjustarUltimaColumna();

            // Revisa cada minuto por si hay que cerrar la jornada
            // automáticamente a las 12h mientras el usuario tiene esta
            // pestaña abierta (si no la tiene abierta, se revisa igualmente
            // la próxima vez que entre en Mis fichajes).
            timerRevision.Interval = 60_000;
            timerRevision.Tick += (s, e) => ActualizarEstado();
        }

        private void UcFichaje_Load(object sender, EventArgs e)
        {
            ActualizarEstado();
            CargarHistorial();
            AjustarUltimaColumna();
            timerRevision.Start();
        }

        /// <summary>
        /// Hace que "Horas trabajadas" ocupe siempre todo el ancho que
        /// quede libre en la tabla, para que nunca aparezca una franja
        /// vacía a la derecha (lo que parecía una "columna fantasma").
        /// </summary>
        private void AjustarUltimaColumna()
        {
            int anchoUsado = colFecha.Width + colEntrada.Width + colSalida.Width;
            int anchoRestante = lvHistorial.ClientSize.Width - anchoUsado;
            colHoras.Width = Math.Max(anchoRestante, 120);
        }

        private void lvHistorial_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using var fondo = new SolidBrush(ColorCabecera);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            using var fuenteNegrita = new Font(lvHistorial.Font, FontStyle.Bold);
            var bounds = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, fuenteNegrita, bounds, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void lvHistorial_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            // Cada celda se pinta individualmente en DrawSubItem.
        }

        private void lvHistorial_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            bool seleccionado = e.Item.Selected;

            using var fondo = new SolidBrush(seleccionado ? SystemColors.Highlight : Color.White);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            var color = seleccionado
                ? SystemColors.HighlightText
                : e.ColumnIndex switch
                {
                    1 => ColorEntrada, // columna "Entrada"
                    2 => ColorSalida,  // columna "Salida"
                    _ => e.Item.ForeColor
                };

            var bounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lvHistorial.Font, bounds, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void btnFichar_Click(object sender, EventArgs e)
        {
            btnFichar.Enabled = false;
            try
            {
                var estadoAnterior = _fichajeServicio.ObtenerEstadoActual(_usuarioActual.IdUsuario);
                var estado = _fichajeServicio.Fichar(_usuarioActual.IdUsuario);

                PintarEstado(estado);
                CargarHistorial();

                var accion = estadoAnterior.JornadaAbierta ? "salida" : "entrada";
                MessageBox.Show($"Fichaje de {accion} registrado a las {DateTime.Now:HH:mm}.",
                    "Fichaje registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido fichar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al fichar. Inténtalo de nuevo.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnFichar.Enabled = true;
            }
        }

        private void ActualizarEstado()
        {
            try
            {
                var estado = _fichajeServicio.ObtenerEstadoActual(_usuarioActual.IdUsuario);
                PintarEstado(estado);

                if (estado.SeCerroAutomaticamente)
                {
                    CargarHistorial();
                    MessageBox.Show(
                        "Tu jornada de hoy se ha cerrado automáticamente al superar las 12 horas desde el fichaje de entrada.",
                        "Jornada cerrada automáticamente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido comprobar tu jornada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PintarEstado(EstadoFichaje estado)
        {
            if (estado.JornadaAbierta)
            {
                lblEstado.Text = $"Jornada iniciada hoy a las {estado.HoraEntrada:hh\\:mm}";
                lblEstado.ForeColor = System.Drawing.Color.FromArgb(20, 130, 20);
                btnFichar.Text = "Fichar salida";
            }
            else
            {
                lblEstado.Text = "No has iniciado tu jornada hoy";
                lblEstado.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
                btnFichar.Text = "Fichar entrada";
            }
        }

        private void CargarHistorial()
        {
            try
            {
                lvHistorial.Items.Clear();
                var fichajes = _fichajeServicio.ObtenerUltimosFichajes(_usuarioActual.IdUsuario);

                foreach (var f in fichajes)
                {
                    var item = new ListViewItem(f.Fecha.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(f.HoraEntrada.ToString(@"hh\:mm"));
                    item.SubItems.Add(f.HoraSalida?.ToString(@"hh\:mm") ?? "—");
                    item.SubItems.Add(f.HorasTrabajadas?.ToString("0.00") ?? "—");
                    lvHistorial.Items.Add(item);
                }
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido cargar el historial",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
