namespace TimeTrackPlus.Presentacion
{
    partial class UcConfiguracion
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
            this.lblTitulo = new System.Windows.Forms.Label();

            this.lblNombreEtiqueta = new System.Windows.Forms.Label();
            this.lblNombreValor = new System.Windows.Forms.Label();
            this.lblApellidosEtiqueta = new System.Windows.Forms.Label();
            this.lblApellidosValor = new System.Windows.Forms.Label();
            this.lblEmailEtiqueta = new System.Windows.Forms.Label();
            this.lblEmailValor = new System.Windows.Forms.Label();
            this.lblRolEtiqueta = new System.Windows.Forms.Label();
            this.lblRolValor = new System.Windows.Forms.Label();

            this.btnCambiarContrasena = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(40, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(160, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Configuración";
            //
            // lblNombreEtiqueta
            //
            this.lblNombreEtiqueta.AutoSize = true;
            this.lblNombreEtiqueta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreEtiqueta.Location = new System.Drawing.Point(40, 90);
            this.lblNombreEtiqueta.Name = "lblNombreEtiqueta";
            this.lblNombreEtiqueta.Size = new System.Drawing.Size(60, 15);
            this.lblNombreEtiqueta.TabIndex = 1;
            this.lblNombreEtiqueta.Text = "Nombre";
            //
            // lblNombreValor
            //
            this.lblNombreValor.AutoSize = true;
            this.lblNombreValor.Location = new System.Drawing.Point(200, 90);
            this.lblNombreValor.Name = "lblNombreValor";
            this.lblNombreValor.Size = new System.Drawing.Size(50, 15);
            this.lblNombreValor.TabIndex = 2;
            this.lblNombreValor.Text = "-";
            //
            // lblApellidosEtiqueta
            //
            this.lblApellidosEtiqueta.AutoSize = true;
            this.lblApellidosEtiqueta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApellidosEtiqueta.Location = new System.Drawing.Point(40, 125);
            this.lblApellidosEtiqueta.Name = "lblApellidosEtiqueta";
            this.lblApellidosEtiqueta.Size = new System.Drawing.Size(70, 15);
            this.lblApellidosEtiqueta.TabIndex = 3;
            this.lblApellidosEtiqueta.Text = "Apellidos";
            //
            // lblApellidosValor
            //
            this.lblApellidosValor.AutoSize = true;
            this.lblApellidosValor.Location = new System.Drawing.Point(200, 125);
            this.lblApellidosValor.Name = "lblApellidosValor";
            this.lblApellidosValor.Size = new System.Drawing.Size(50, 15);
            this.lblApellidosValor.TabIndex = 4;
            this.lblApellidosValor.Text = "-";
            //
            // lblEmailEtiqueta
            //
            this.lblEmailEtiqueta.AutoSize = true;
            this.lblEmailEtiqueta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmailEtiqueta.Location = new System.Drawing.Point(40, 160);
            this.lblEmailEtiqueta.Name = "lblEmailEtiqueta";
            this.lblEmailEtiqueta.Size = new System.Drawing.Size(38, 15);
            this.lblEmailEtiqueta.TabIndex = 5;
            this.lblEmailEtiqueta.Text = "Email";
            //
            // lblEmailValor
            //
            this.lblEmailValor.AutoSize = true;
            this.lblEmailValor.Location = new System.Drawing.Point(200, 160);
            this.lblEmailValor.Name = "lblEmailValor";
            this.lblEmailValor.Size = new System.Drawing.Size(50, 15);
            this.lblEmailValor.TabIndex = 6;
            this.lblEmailValor.Text = "-";
            //
            // lblRolEtiqueta
            //
            this.lblRolEtiqueta.AutoSize = true;
            this.lblRolEtiqueta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRolEtiqueta.Location = new System.Drawing.Point(40, 195);
            this.lblRolEtiqueta.Name = "lblRolEtiqueta";
            this.lblRolEtiqueta.Size = new System.Drawing.Size(30, 15);
            this.lblRolEtiqueta.TabIndex = 7;
            this.lblRolEtiqueta.Text = "Rol";
            //
            // lblRolValor
            //
            this.lblRolValor.AutoSize = true;
            this.lblRolValor.Location = new System.Drawing.Point(200, 195);
            this.lblRolValor.Name = "lblRolValor";
            this.lblRolValor.Size = new System.Drawing.Size(50, 15);
            this.lblRolValor.TabIndex = 8;
            this.lblRolValor.Text = "-";
            //
            // btnCambiarContrasena
            //
            this.btnCambiarContrasena.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCambiarContrasena.Location = new System.Drawing.Point(40, 250);
            this.btnCambiarContrasena.Name = "btnCambiarContrasena";
            this.btnCambiarContrasena.Size = new System.Drawing.Size(260, 40);
            this.btnCambiarContrasena.TabIndex = 9;
            this.btnCambiarContrasena.Text = "Cambiar contraseña por email";
            this.btnCambiarContrasena.UseVisualStyleBackColor = true;
            this.btnCambiarContrasena.Click += new System.EventHandler(this.btnCambiarContrasena_Click);
            //
            // UcConfiguracion
            //
            this.Controls.Add(this.btnCambiarContrasena);
            this.Controls.Add(this.lblRolValor);
            this.Controls.Add(this.lblRolEtiqueta);
            this.Controls.Add(this.lblEmailValor);
            this.Controls.Add(this.lblEmailEtiqueta);
            this.Controls.Add(this.lblApellidosValor);
            this.Controls.Add(this.lblApellidosEtiqueta);
            this.Controls.Add(this.lblNombreValor);
            this.Controls.Add(this.lblNombreEtiqueta);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UcConfiguracion";
            this.Size = new System.Drawing.Size(650, 500);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombreEtiqueta;
        private System.Windows.Forms.Label lblNombreValor;
        private System.Windows.Forms.Label lblApellidosEtiqueta;
        private System.Windows.Forms.Label lblApellidosValor;
        private System.Windows.Forms.Label lblEmailEtiqueta;
        private System.Windows.Forms.Label lblEmailValor;
        private System.Windows.Forms.Label lblRolEtiqueta;
        private System.Windows.Forms.Label lblRolValor;
        private System.Windows.Forms.Button btnCambiarContrasena;
    }
}
