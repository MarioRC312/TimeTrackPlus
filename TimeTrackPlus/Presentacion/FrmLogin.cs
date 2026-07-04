using System;
using System.Windows.Forms;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    public partial class FrmLogin : Form
    {
        private readonly AutenticacionServicio _autenticacionServicio = new AutenticacionServicio();

        /// <summary>
        /// Usuario que ha iniciado sesión correctamente, o null si la
        /// ventana se cerró sin llegar a autenticarse (p.ej. el usuario le
        /// da a la X). Program.cs decide qué hacer según este valor.
        /// </summary>
        public Usuario UsuarioAutenticado { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            btnEntrar.Enabled = false;

            try
            {
                UsuarioAutenticado = _autenticacionServicio.Login(txtEmail.Text, txtContrasena.Text);
                Close();
            }
            catch (AppException ex)
            {
                // Errores "esperados": credenciales incorrectas, campos vacíos,
                // fallo de conexión a BD ya traducido a un mensaje entendible.
                MessageBox.Show(ex.Message, "No se puede iniciar sesión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                // Cualquier otra cosa no prevista: no se muestra el detalle
                // técnico al usuario, pero aquí es donde engancharías un
                // logger (archivo, Event Log...) si lo añades más adelante.
                MessageBox.Show("Ha ocurrido un error inesperado. Inténtalo de nuevo más tarde.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEntrar.Enabled = true;
            }
        }

        private void txtContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            btnEntrar_Click(sender, e);
        }
    }
}
