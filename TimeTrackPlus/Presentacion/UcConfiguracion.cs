using System.Windows.Forms;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>Panel de Configuración: datos del usuario y cambio de contraseña por email.</summary>
    public partial class UcConfiguracion : UserControl
    {
        private readonly Usuario _usuarioActual;

        public UcConfiguracion(Usuario usuarioActual)
        {
            _usuarioActual = usuarioActual;
            InitializeComponent();

            lblNombreValor.Text = _usuarioActual.Nombre;
            lblApellidosValor.Text = _usuarioActual.Apellidos;
            lblEmailValor.Text = _usuarioActual.Email;
            lblRolValor.Text = TraducirRol(_usuarioActual.Rol);
        }

        private void btnCambiarContrasena_Click(object sender, System.EventArgs e)
        {
            using var frm = new FrmRecuperarContrasena(_usuarioActual.Email);
            frm.ShowDialog(this);
        }

        private static string TraducirRol(string rol) => rol switch
        {
            "Admin" => "Administrador",
            "Resp" => "Responsable",
            _ => "Empleado"
        };
    }
}
