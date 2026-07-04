namespace TimeTrackPlus.Presentacion
{
    partial class FrmHome
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMenu = new System.Windows.Forms.Panel();
            this.pnlLogoMedio = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnAdministracion = new System.Windows.Forms.Button();
            this.btnEstadisticas = new System.Windows.Forms.Button();
            this.btnMisVacaciones = new System.Windows.Forms.Button();
            this.btnMisFichajes = new System.Windows.Forms.Button();
            this.btnInicio = new System.Windows.Forms.Button();
            this.panelContenido = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.pnlLogoMedio.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.SuspendLayout();
            //
            // panelMenu (sidebar oscura, igual que la captura de referencia)
            //
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelMenu.Controls.Add(this.btnCerrarSesion);
            this.panelMenu.Controls.Add(this.pnlLogoMedio);
            this.panelMenu.Controls.Add(this.btnConfiguracion);
            this.panelMenu.Controls.Add(this.btnAdministracion);
            this.panelMenu.Controls.Add(this.btnEstadisticas);
            this.panelMenu.Controls.Add(this.btnMisVacaciones);
            this.panelMenu.Controls.Add(this.btnMisFichajes);
            this.panelMenu.Controls.Add(this.btnInicio);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(167, 683);
            this.panelMenu.TabIndex = 0;
            //
            // pnlLogoMedio (ocupa todo el hueco libre entre el menú y
            // "Cerrar sesión"; el logo se centra dentro de él por código)
            //
            this.pnlLogoMedio.Controls.Add(this.picLogo);
            this.pnlLogoMedio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogoMedio.Name = "pnlLogoMedio";
            this.pnlLogoMedio.TabIndex = 100;
            //
            // picLogo (tamaño fijo; su posición se centra por código en FrmHome.cs)
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Size = new System.Drawing.Size(130, 107);
            this.picLogo.Name = "picLogo";
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            //
            // Botones del menú (por ahora solo estilo; la navegación se
            // añade en el siguiente paso).
            //
            this.btnInicio.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.ForeColor = System.Drawing.Color.White;
            this.btnInicio.Height = 40;
            this.btnInicio.Text = "Inicio";
            this.btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);

            this.btnMisFichajes.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMisFichajes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMisFichajes.ForeColor = System.Drawing.Color.White;
            this.btnMisFichajes.Height = 40;
            this.btnMisFichajes.Text = "Mis fichajes";
            this.btnMisFichajes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMisFichajes.UseVisualStyleBackColor = false;
            this.btnMisFichajes.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            this.btnMisVacaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMisVacaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMisVacaciones.ForeColor = System.Drawing.Color.White;
            this.btnMisVacaciones.Height = 40;
            this.btnMisVacaciones.Text = "Mis vacaciones";
            this.btnMisVacaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMisVacaciones.UseVisualStyleBackColor = false;
            this.btnMisVacaciones.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            this.btnEstadisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEstadisticas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEstadisticas.ForeColor = System.Drawing.Color.White;
            this.btnEstadisticas.Height = 40;
            this.btnEstadisticas.Text = "Estadísticas";
            this.btnEstadisticas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEstadisticas.UseVisualStyleBackColor = false;
            this.btnEstadisticas.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            this.btnAdministracion.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAdministracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdministracion.ForeColor = System.Drawing.Color.White;
            this.btnAdministracion.Height = 40;
            this.btnAdministracion.Text = "Administración";
            this.btnAdministracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdministracion.UseVisualStyleBackColor = false;
            this.btnAdministracion.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            this.btnConfiguracion.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguracion.ForeColor = System.Drawing.Color.White;
            this.btnConfiguracion.Height = 40;
            this.btnConfiguracion.Text = "Configuración";
            this.btnConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfiguracion.UseVisualStyleBackColor = false;
            this.btnConfiguracion.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            this.btnCerrarSesion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Height = 40;
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            //
            // panelContenido (aquí se irán cargando los distintos paneles)
            //
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(238, 238, 238);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(167, 0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.TabIndex = 1;
            //
            // FrmHome
            //
            this.ClientSize = new System.Drawing.Size(1024, 683);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelMenu);
            this.Name = "FrmHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmHome";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlLogoMedio.ResumeLayout(false);
            this.panelContenido.ResumeLayout(false);
            this.panelContenido.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlLogoMedio;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnMisFichajes;
        private System.Windows.Forms.Button btnMisVacaciones;
        private System.Windows.Forms.Button btnEstadisticas;
        private System.Windows.Forms.Button btnAdministracion;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Panel panelContenido;
    }
}
