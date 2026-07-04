using System;
using System.Drawing;
using System.Windows.Forms;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Panel de Administración (solo visible para el Admin): formulario
    /// para dar de alta empleados/responsables nuevos, listado de la
    /// plantilla actual y baja de usuarios.
    /// </summary>
    public partial class UcAdministracion : UserControl
    {
        private static readonly Color ColorCabecera = Color.FromArgb(90, 90, 90);

        private readonly Usuario _usuarioActual;
        private readonly AdministracionServicio _administracionServicio = new AdministracionServicio();

        public UcAdministracion(Usuario usuarioActual)
        {
            _usuarioActual = usuarioActual;
            InitializeComponent();

            cmbRol.Items.Clear();
            cmbRol.Items.Add("Empleado");
            cmbRol.Items.Add("Resp");
            cmbRol.SelectedIndex = 0;

            Load += (s, e) => CargarUsuarios();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                _administracionServicio.CrearUsuario(
                    txtNombre.Text, txtApellidos.Text, txtEmail.Text, txtContrasena.Text,
                    cmbRol.SelectedItem?.ToString());

                MessageBox.Show("Usuario creado correctamente.", "Hecho",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido crear el usuario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al crear el usuario.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnEliminar.Enabled = lvUsuarios.SelectedItems.Count > 0;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lvUsuarios.SelectedItems.Count == 0) return;

            var seleccionado = lvUsuarios.SelectedItems[0];
            var (idUsuario, rol) = ((int IdUsuario, string Rol))seleccionado.Tag;
            string nombre = seleccionado.Text;

            var respuesta = MessageBox.Show(
                $"¿Seguro que quieres eliminar a {nombre}?\n\n" +
                "Esto borrará también todo su historial de fichajes y sus solicitudes " +
                "de vacaciones. Esta acción no se puede deshacer.",
                "Eliminar usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _administracionServicio.EliminarUsuario(_usuarioActual, idUsuario, rol);

                MessageBox.Show("Usuario eliminado correctamente.", "Hecho",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarUsuarios();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido eliminar el usuario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al eliminar el usuario.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEmail.Clear();
            txtContrasena.Clear();
            cmbRol.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private void CargarUsuarios()
        {
            try
            {
                lvUsuarios.Items.Clear();
                foreach (var u in _administracionServicio.ObtenerUsuarios())
                {
                    var item = new ListViewItem(u.NombreCompleto) { Tag = (u.IdUsuario, u.Rol) };
                    item.SubItems.Add(u.Email);
                    item.SubItems.Add(u.Rol);
                    lvUsuarios.Items.Add(item);
                }

                btnEliminar.Enabled = false;
                AjustarUltimaColumna(lvUsuarios, colUsuarioRol, colUsuarioNombre, colUsuarioEmail);
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido cargar el listado de usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lvUsuarios_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using var fondo = new SolidBrush(ColorCabecera);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            using var fuenteNegrita = new Font(lvUsuarios.Font, FontStyle.Bold);
            var bounds = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, fuenteNegrita, bounds, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void lvUsuarios_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            // Cada celda se pinta individualmente en DrawSubItem.
        }

        private void lvUsuarios_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            bool seleccionado = e.Item.Selected;

            using var fondo = new SolidBrush(seleccionado ? SystemColors.Highlight : Color.White);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            var color = seleccionado ? SystemColors.HighlightText : e.Item.ForeColor;

            var bounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lvUsuarios.Font, bounds, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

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
    }
}
