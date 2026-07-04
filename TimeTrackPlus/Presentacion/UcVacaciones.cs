using System;
using System.Drawing;
using System.Windows.Forms;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Panel de vacaciones. Lo que se ve cambia según el rol:
    /// - Empleado: calendario para pedir + lista de "mis solicitudes".
    /// - Resp: lo mismo que Empleado + solicitudes de Empleados por aprobar.
    /// - Admin: solo solicitudes de Resp por aprobar (no puede pedir).
    /// Las dos tablas usan la misma cabecera gris/blanca en negrita que
    /// "Mis fichajes" (OwnerDraw). A diferencia de esa pantalla, aquí NO se
    /// ancla la tabla de pendientes al alto disponible: su tamaño se deja
    /// fijo a propósito para que nunca tape los botones Aprobar/Denegar.
    /// </summary>
    public partial class UcVacaciones : UserControl
    {
        private static readonly Color ColorCabecera = Color.FromArgb(90, 90, 90);

        private readonly Usuario _usuarioActual;
        private readonly VacacionServicio _vacacionServicio = new VacacionServicio();

        public UcVacaciones(Usuario usuarioActual)
        {
            _usuarioActual = usuarioActual;
            InitializeComponent();

            bool puedeSolicitar = !_usuarioActual.EsAdmin;
            bool puedeAprobar = _usuarioActual.Rol == "Resp" || _usuarioActual.Rol == "Admin";

            pnlSolicitud.Visible = puedeSolicitar;
            pnlMisSolicitudes.Visible = puedeSolicitar;
            pnlPendientes.Visible = puedeAprobar;

            mcSolicitar.MinDate = DateTime.Today;

            Load += (s, e) =>
            {
                if (puedeSolicitar) CargarResumen();
                if (puedeAprobar) CargarPendientes();
            };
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

            var color = seleccionado ? SystemColors.HighlightText : e.Item.ForeColor;

            var bounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lv.Font, bounds, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        /// <summary>
        /// Hace que la última columna ocupe justo el ancho que quede libre
        /// en la tabla, para que no aparezca una franja vacía a la derecha
        /// (el mismo ajuste que en "Mis fichajes"). Al llamarse solo una
        /// vez tras cargar los datos -y no en un evento Resize- el alto de
        /// la tabla nunca cambia, así que jamás llega a tapar los botones.
        /// </summary>
        private static void AjustarUltimaColumna(ListView lv, ColumnHeader ultima, params ColumnHeader[] anteriores)
        {
            int usado = 0;
            foreach (var col in anteriores) usado += col.Width;

            int restante = lv.ClientSize.Width - usado;
            ultima.Width = Math.Max(restante, 80);
        }

        private void btnSolicitar_Click(object sender, EventArgs e)
        {
            try
            {
                _vacacionServicio.SolicitarVacaciones(
                    _usuarioActual, mcSolicitar.SelectionStart, mcSolicitar.SelectionEnd);

                MessageBox.Show("Solicitud de vacaciones enviada correctamente. Quedará pendiente de aprobación.",
                    "Solicitud enviada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarResumen();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido solicitar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al solicitar las vacaciones.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAprobar_Click(object sender, EventArgs e) => ResolverSeleccionada(aprobar: true);

        private void btnDenegar_Click(object sender, EventArgs e) => ResolverSeleccionada(aprobar: false);

        private void ResolverSeleccionada(bool aprobar)
        {
            if (lvPendientes.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona primero una solicitud de la lista.",
                    "Ninguna solicitud seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idVacacion = (int)lvPendientes.SelectedItems[0].Tag;

                if (aprobar)
                    _vacacionServicio.AprobarSolicitud(idVacacion);
                else
                    _vacacionServicio.DenegarSolicitud(idVacacion);

                MessageBox.Show($"Solicitud {(aprobar ? "aprobada" : "denegada")} correctamente.",
                    "Hecho", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarPendientes();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido actualizar la solicitud",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al resolver la solicitud.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarResumen()
        {
            try
            {
                var resumen = _vacacionServicio.ObtenerResumen(_usuarioActual.IdUsuario);

                lblDiasDisponibles.Text = $"Días disponibles este año: {resumen.DiasDisponibles} / 20";

                lvMisSolicitudes.Items.Clear();
                foreach (var v in resumen.MisSolicitudes)
                {
                    var item = new ListViewItem(v.FechaInicio.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(v.FechaFin.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(v.DiasSolicitados.ToString());
                    item.SubItems.Add(v.Estado);
                    item.ForeColor = ColorSegunEstado(v.Estado);
                    lvMisSolicitudes.Items.Add(item);
                }

                AjustarUltimaColumna(lvMisSolicitudes, colMisEstado, colMisInicio, colMisFin, colMisDias);
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido cargar tu resumen de vacaciones",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarPendientes()
        {
            try
            {
                lvPendientes.Items.Clear();
                var pendientes = _vacacionServicio.ObtenerPendientesParaAprobar(_usuarioActual);

                foreach (var v in pendientes)
                {
                    var item = new ListViewItem(v.NombreSolicitante) { Tag = v.IdVacacion };
                    item.SubItems.Add(v.FechaInicio.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(v.FechaFin.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(v.DiasSolicitados.ToString());
                    lvPendientes.Items.Add(item);
                }

                lblPendientesTitulo.Text = pendientes.Count == 0
                    ? "No hay solicitudes pendientes"
                    : $"Solicitudes pendientes de aprobar ({pendientes.Count})";

                AjustarUltimaColumna(lvPendientes, colPendDias, colPendSolicitante, colPendInicio, colPendFin);
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se han podido cargar las solicitudes pendientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static System.Drawing.Color ColorSegunEstado(string estado) => estado switch
        {
            "Aprobada" => System.Drawing.Color.FromArgb(20, 130, 20),
            "Denegada" => System.Drawing.Color.FromArgb(180, 30, 30),
            _ => System.Drawing.Color.FromArgb(160, 110, 0) // Pendiente
        };
    }
}
