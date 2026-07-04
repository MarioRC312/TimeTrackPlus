using System;
using System.Windows.Forms;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Diálogo modal para cambiar la contraseña mediante un código enviado
    /// por email. Paso 1: pedir el código. Paso 2 (una vez enviado):
    /// introducir código + nueva contraseña.
    /// </summary>
    public partial class FrmRecuperarContrasena : Form
    {
        private readonly string _email;
        private readonly RecuperacionContrasenaServicio _servicio = new RecuperacionContrasenaServicio();
        private int _segundosCooldown;

        public FrmRecuperarContrasena(string email)
        {
            _email = email;
            InitializeComponent();

            txtEmail.Text = email;
            pnlCodigo.Visible = false;
            timerCooldown.Tick += TimerCooldown_Tick;
        }

        private void btnEnviarCodigo_Click(object sender, EventArgs e)
        {
            try
            {
                btnEnviarCodigo.Enabled = false;
                _servicio.SolicitarCodigo(_email);

                MessageBox.Show(
                    "Si ese email está registrado, te hemos enviado un código. Revisa tu bandeja de entrada (y la carpeta de spam).",
                    "Código enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                pnlCodigo.Visible = true;
                IniciarCooldown();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido enviar el código",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnEnviarCodigo.Enabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al enviar el código.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnEnviarCodigo.Enabled = true;
            }
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            if (txtNuevaContrasena.Text != txtConfirmarContrasena.Text)
            {
                MessageBox.Show("Las dos contraseñas no coinciden.", "Revisa la contraseña",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _servicio.ConfirmarCambio(_email, txtCodigo.Text, txtNuevaContrasena.Text);

                MessageBox.Show("Contraseña actualizada correctamente. Ya puedes usarla para iniciar sesión.",
                    "Hecho", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido cambiar la contraseña",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al cambiar la contraseña.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Evita que se pueda machacar a "Enviar código" y saturar el correo.</summary>
        private void IniciarCooldown()
        {
            _segundosCooldown = 30;
            timerCooldown.Start();
            ActualizarTextoCooldown();
        }

        private void TimerCooldown_Tick(object sender, EventArgs e)
        {
            _segundosCooldown--;

            if (_segundosCooldown <= 0)
            {
                timerCooldown.Stop();
                btnEnviarCodigo.Enabled = true;
                btnEnviarCodigo.Text = "Reenviar código";
                return;
            }

            ActualizarTextoCooldown();
        }

        private void ActualizarTextoCooldown()
        {
            btnEnviarCodigo.Text = $"Reenviar código ({_segundosCooldown}s)";
        }
    }
}
