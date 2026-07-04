namespace TimeTrackPlus.Presentacion
{
    partial class UcAdministracion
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
            this.flpContenedor = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitulo = new System.Windows.Forms.Label();

            this.pnlFormulario = new System.Windows.Forms.Panel();
            this.accentFormulario = new System.Windows.Forms.Panel();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnCrear = new System.Windows.Forms.Button();

            this.pnlListado = new System.Windows.Forms.Panel();
            this.lblUsuariosTitulo = new System.Windows.Forms.Label();
            this.lvUsuarios = new System.Windows.Forms.ListView();
            this.colUsuarioNombre = new System.Windows.Forms.ColumnHeader();
            this.colUsuarioEmail = new System.Windows.Forms.ColumnHeader();
            this.colUsuarioRol = new System.Windows.Forms.ColumnHeader();
            this.btnEliminar = new System.Windows.Forms.Button();

            this.flpContenedor.SuspendLayout();
            this.pnlFormulario.SuspendLayout();
            this.pnlListado.SuspendLayout();
            this.SuspendLayout();
            //
            // flpContenedor
            //
            this.flpContenedor.AutoScroll = true;
            this.flpContenedor.Controls.Add(this.lblTitulo);
            this.flpContenedor.Controls.Add(this.pnlFormulario);
            this.flpContenedor.Controls.Add(this.pnlListado);
            this.flpContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpContenedor.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpContenedor.Location = new System.Drawing.Point(0, 0);
            this.flpContenedor.Name = "flpContenedor";
            this.flpContenedor.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.flpContenedor.Size = new System.Drawing.Size(720, 780);
            this.flpContenedor.TabIndex = 0;
            this.flpContenedor.WrapContents = false;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(180, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Administración";
            //
            // pnlFormulario (tarjeta blanca con acento de color, como en Inicio)
            //
            this.pnlFormulario.BackColor = System.Drawing.Color.White;
            this.pnlFormulario.Controls.Add(this.btnCrear);
            this.pnlFormulario.Controls.Add(this.cmbRol);
            this.pnlFormulario.Controls.Add(this.lblRol);
            this.pnlFormulario.Controls.Add(this.txtContrasena);
            this.pnlFormulario.Controls.Add(this.lblContrasena);
            this.pnlFormulario.Controls.Add(this.txtEmail);
            this.pnlFormulario.Controls.Add(this.lblEmail);
            this.pnlFormulario.Controls.Add(this.txtApellidos);
            this.pnlFormulario.Controls.Add(this.lblApellidos);
            this.pnlFormulario.Controls.Add(this.txtNombre);
            this.pnlFormulario.Controls.Add(this.lblNombre);
            this.pnlFormulario.Controls.Add(this.accentFormulario);
            this.pnlFormulario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 25);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(440, 375);
            this.pnlFormulario.TabIndex = 1;
            //
            // accentFormulario (franja de color superior, igual que las tarjetas de Inicio)
            //
            this.accentFormulario.BackColor = System.Drawing.Color.FromArgb(0, 172, 193);
            this.accentFormulario.Dock = System.Windows.Forms.DockStyle.Top;
            this.accentFormulario.Height = 8;
            this.accentFormulario.Name = "accentFormulario";
            this.accentFormulario.TabIndex = 11;
            //
            // lblNombre
            //
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(24, 24);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(60, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            this.txtNombre.Location = new System.Drawing.Point(24, 44);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(390, 23);
            this.txtNombre.TabIndex = 1;
            //
            // lblApellidos
            //
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApellidos.Location = new System.Drawing.Point(24, 79);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Size = new System.Drawing.Size(70, 15);
            this.lblApellidos.TabIndex = 2;
            this.lblApellidos.Text = "Apellidos";
            //
            // txtApellidos
            //
            this.txtApellidos.Location = new System.Drawing.Point(24, 99);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(390, 23);
            this.txtApellidos.TabIndex = 3;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(24, 134);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(90, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email de empresa";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(24, 154);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(390, 23);
            this.txtEmail.TabIndex = 5;
            //
            // lblContrasena
            //
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContrasena.Location = new System.Drawing.Point(24, 189);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Size = new System.Drawing.Size(90, 15);
            this.lblContrasena.TabIndex = 6;
            this.lblContrasena.Text = "Contraseña inicial";
            //
            // txtContrasena
            //
            this.txtContrasena.Location = new System.Drawing.Point(24, 209);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.PasswordChar = '●';
            this.txtContrasena.Size = new System.Drawing.Size(390, 23);
            this.txtContrasena.TabIndex = 7;
            //
            // lblRol
            //
            this.lblRol.AutoSize = true;
            this.lblRol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRol.Location = new System.Drawing.Point(24, 244);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(30, 15);
            this.lblRol.TabIndex = 8;
            this.lblRol.Text = "Rol";
            //
            // cmbRol
            //
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.Location = new System.Drawing.Point(24, 264);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(220, 23);
            this.cmbRol.TabIndex = 9;
            //
            // btnCrear
            //
            this.btnCrear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCrear.Location = new System.Drawing.Point(24, 309);
            this.btnCrear.Name = "btnCrear";
            this.btnCrear.Size = new System.Drawing.Size(220, 42);
            this.btnCrear.TabIndex = 10;
            this.btnCrear.Text = "Crear usuario";
            this.btnCrear.UseVisualStyleBackColor = true;
            this.btnCrear.Click += new System.EventHandler(this.btnCrear_Click);
            //
            // pnlListado
            //
            this.pnlListado.Controls.Add(this.btnEliminar);
            this.pnlListado.Controls.Add(this.lvUsuarios);
            this.pnlListado.Controls.Add(this.lblUsuariosTitulo);
            this.pnlListado.Name = "pnlListado";
            this.pnlListado.Size = new System.Drawing.Size(640, 350);
            this.pnlListado.TabIndex = 2;
            //
            // lblUsuariosTitulo
            //
            this.lblUsuariosTitulo.AutoSize = true;
            this.lblUsuariosTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUsuariosTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblUsuariosTitulo.Name = "lblUsuariosTitulo";
            this.lblUsuariosTitulo.Size = new System.Drawing.Size(160, 20);
            this.lblUsuariosTitulo.TabIndex = 0;
            this.lblUsuariosTitulo.Text = "Plantilla actual";
            //
            // lvUsuarios
            //
            this.lvUsuarios.Columns.Add(this.colUsuarioNombre);
            this.lvUsuarios.Columns.Add(this.colUsuarioEmail);
            this.lvUsuarios.Columns.Add(this.colUsuarioRol);
            this.lvUsuarios.FullRowSelect = true;
            this.lvUsuarios.MultiSelect = false;
            this.lvUsuarios.GridLines = true;
            this.lvUsuarios.OwnerDraw = true;
            this.lvUsuarios.Location = new System.Drawing.Point(0, 30);
            this.lvUsuarios.Name = "lvUsuarios";
            this.lvUsuarios.Size = new System.Drawing.Size(640, 260);
            this.lvUsuarios.TabIndex = 1;
            this.lvUsuarios.UseCompatibleStateImageBehavior = false;
            this.lvUsuarios.View = System.Windows.Forms.View.Details;
            this.lvUsuarios.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.lvUsuarios_DrawColumnHeader);
            this.lvUsuarios.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.lvUsuarios_DrawItem);
            this.lvUsuarios.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.lvUsuarios_DrawSubItem);
            this.lvUsuarios.SelectedIndexChanged += new System.EventHandler(this.lvUsuarios_SelectedIndexChanged);
            //
            // colUsuarioNombre
            //
            this.colUsuarioNombre.Text = "Nombre";
            this.colUsuarioNombre.Width = 220;
            //
            // colUsuarioEmail
            //
            this.colUsuarioEmail.Text = "Email";
            this.colUsuarioEmail.Width = 250;
            //
            // colUsuarioRol
            //
            this.colUsuarioRol.Text = "Rol";
            this.colUsuarioRol.Width = 120;
            //
            // btnEliminar
            //
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(250, 220, 220);
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Location = new System.Drawing.Point(0, 300);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(200, 38);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "Eliminar usuario seleccionado";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // UcAdministracion
            //
            this.Controls.Add(this.flpContenedor);
            this.Name = "UcAdministracion";
            this.Size = new System.Drawing.Size(720, 780);
            this.flpContenedor.ResumeLayout(false);
            this.flpContenedor.PerformLayout();
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.pnlListado.ResumeLayout(false);
            this.pnlListado.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.FlowLayoutPanel flpContenedor;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Panel accentFormulario;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnCrear;

        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.Label lblUsuariosTitulo;
        private System.Windows.Forms.ListView lvUsuarios;
        private System.Windows.Forms.ColumnHeader colUsuarioNombre;
        private System.Windows.Forms.ColumnHeader colUsuarioEmail;
        private System.Windows.Forms.ColumnHeader colUsuarioRol;
        private System.Windows.Forms.Button btnEliminar;
    }
}
