namespace TimeTrackPlus.Presentacion
{
    partial class UcVacaciones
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
            this.pnlSolicitud = new System.Windows.Forms.Panel();
            this.mcSolicitar = new System.Windows.Forms.MonthCalendar();
            this.btnSolicitar = new System.Windows.Forms.Button();
            this.lblDiasDisponibles = new System.Windows.Forms.Label();

            this.pnlMisSolicitudes = new System.Windows.Forms.Panel();
            this.lvMisSolicitudes = new System.Windows.Forms.ListView();
            this.colMisInicio = new System.Windows.Forms.ColumnHeader();
            this.colMisFin = new System.Windows.Forms.ColumnHeader();
            this.colMisDias = new System.Windows.Forms.ColumnHeader();
            this.colMisEstado = new System.Windows.Forms.ColumnHeader();
            this.lblMisSolicitudesTitulo = new System.Windows.Forms.Label();

            this.pnlPendientes = new System.Windows.Forms.Panel();
            this.lvPendientes = new System.Windows.Forms.ListView();
            this.colPendSolicitante = new System.Windows.Forms.ColumnHeader();
            this.colPendInicio = new System.Windows.Forms.ColumnHeader();
            this.colPendFin = new System.Windows.Forms.ColumnHeader();
            this.colPendDias = new System.Windows.Forms.ColumnHeader();
            this.lblPendientesTitulo = new System.Windows.Forms.Label();
            this.btnAprobar = new System.Windows.Forms.Button();
            this.btnDenegar = new System.Windows.Forms.Button();

            this.flpContenedor.SuspendLayout();
            this.pnlSolicitud.SuspendLayout();
            this.pnlMisSolicitudes.SuspendLayout();
            this.pnlPendientes.SuspendLayout();
            this.SuspendLayout();
            //
            // flpContenedor (contenedor vertical: solo se ven los bloques
            // que corresponden al rol del usuario, y se reordenan solos
            // porque un FlowLayoutPanel ignora los controles ocultos)
            //
            this.flpContenedor.AutoScroll = true;
            this.flpContenedor.Controls.Add(this.lblTitulo);
            this.flpContenedor.Controls.Add(this.pnlSolicitud);
            this.flpContenedor.Controls.Add(this.pnlMisSolicitudes);
            this.flpContenedor.Controls.Add(this.pnlPendientes);
            this.flpContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpContenedor.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpContenedor.Location = new System.Drawing.Point(0, 0);
            this.flpContenedor.Name = "flpContenedor";
            this.flpContenedor.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.flpContenedor.Size = new System.Drawing.Size(1020, 1000);
            this.flpContenedor.TabIndex = 0;
            this.flpContenedor.WrapContents = false;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(160, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Mis vacaciones";
            //
            // pnlSolicitud
            //
            this.pnlSolicitud.Controls.Add(this.btnSolicitar);
            this.pnlSolicitud.Controls.Add(this.mcSolicitar);
            this.pnlSolicitud.Controls.Add(this.lblDiasDisponibles);
            this.pnlSolicitud.Margin = new System.Windows.Forms.Padding(0, 0, 0, 25);
            this.pnlSolicitud.Name = "pnlSolicitud";
            this.pnlSolicitud.Size = new System.Drawing.Size(900, 260);
            this.pnlSolicitud.TabIndex = 1;
            //
            // lblDiasDisponibles
            //
            this.lblDiasDisponibles.AutoSize = true;
            this.lblDiasDisponibles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiasDisponibles.Location = new System.Drawing.Point(0, 0);
            this.lblDiasDisponibles.Name = "lblDiasDisponibles";
            this.lblDiasDisponibles.Size = new System.Drawing.Size(220, 19);
            this.lblDiasDisponibles.TabIndex = 0;
            this.lblDiasDisponibles.Text = "Días disponibles este año: -- / 20";
            //
            // mcSolicitar
            //
            this.mcSolicitar.Location = new System.Drawing.Point(0, 30);
            this.mcSolicitar.MaxSelectionCount = 25;
            this.mcSolicitar.Name = "mcSolicitar";
            this.mcSolicitar.TabIndex = 1;
            //
            // btnSolicitar
            //
            this.btnSolicitar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSolicitar.Location = new System.Drawing.Point(0, 210);
            this.btnSolicitar.Name = "btnSolicitar";
            this.btnSolicitar.Size = new System.Drawing.Size(220, 40);
            this.btnSolicitar.TabIndex = 2;
            this.btnSolicitar.Text = "Solicitar vacaciones";
            this.btnSolicitar.UseVisualStyleBackColor = true;
            this.btnSolicitar.Click += new System.EventHandler(this.btnSolicitar_Click);
            //
            // pnlMisSolicitudes (tabla grande, posicionamiento absoluto: sin
            // Dock anidado dentro del FlowLayoutPanel, que es justo lo que
            // causaba el colapso de tamaño en pnlPendientes)
            //
            this.pnlMisSolicitudes.Controls.Add(this.lvMisSolicitudes);
            this.pnlMisSolicitudes.Controls.Add(this.lblMisSolicitudesTitulo);
            this.pnlMisSolicitudes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 25);
            this.pnlMisSolicitudes.Name = "pnlMisSolicitudes";
            this.pnlMisSolicitudes.Size = new System.Drawing.Size(900, 420);
            this.pnlMisSolicitudes.TabIndex = 2;
            //
            // lblMisSolicitudesTitulo
            //
            this.lblMisSolicitudesTitulo.AutoSize = true;
            this.lblMisSolicitudesTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMisSolicitudesTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblMisSolicitudesTitulo.Name = "lblMisSolicitudesTitulo";
            this.lblMisSolicitudesTitulo.Size = new System.Drawing.Size(140, 20);
            this.lblMisSolicitudesTitulo.TabIndex = 0;
            this.lblMisSolicitudesTitulo.Text = "Mis solicitudes";
            //
            // lvMisSolicitudes
            //
            this.lvMisSolicitudes.Columns.Add(this.colMisInicio);
            this.lvMisSolicitudes.Columns.Add(this.colMisFin);
            this.lvMisSolicitudes.Columns.Add(this.colMisDias);
            this.lvMisSolicitudes.Columns.Add(this.colMisEstado);
            this.lvMisSolicitudes.FullRowSelect = true;
            this.lvMisSolicitudes.GridLines = true;
            this.lvMisSolicitudes.OwnerDraw = true;
            this.lvMisSolicitudes.Location = new System.Drawing.Point(0, 30);
            this.lvMisSolicitudes.Name = "lvMisSolicitudes";
            this.lvMisSolicitudes.Size = new System.Drawing.Size(900, 390);
            this.lvMisSolicitudes.TabIndex = 1;
            this.lvMisSolicitudes.UseCompatibleStateImageBehavior = false;
            this.lvMisSolicitudes.View = System.Windows.Forms.View.Details;
            this.lvMisSolicitudes.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListView_DrawColumnHeader);
            this.lvMisSolicitudes.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListView_DrawItem);
            this.lvMisSolicitudes.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListView_DrawSubItem);
            //
            // colMisInicio
            //
            this.colMisInicio.Text = "Inicio";
            this.colMisInicio.Width = 120;
            //
            // colMisFin
            //
            this.colMisFin.Text = "Fin";
            this.colMisFin.Width = 120;
            //
            // colMisDias
            //
            this.colMisDias.Text = "Días";
            this.colMisDias.Width = 80;
            //
            // colMisEstado
            //
            this.colMisEstado.Text = "Estado";
            this.colMisEstado.Width = 150;
            //
            // pnlPendientes (misma idea: tabla grande + botones, todo con
            // posicionamiento absoluto y hueco de sobra entre ellos)
            //
            this.pnlPendientes.Controls.Add(this.btnDenegar);
            this.pnlPendientes.Controls.Add(this.btnAprobar);
            this.pnlPendientes.Controls.Add(this.lvPendientes);
            this.pnlPendientes.Controls.Add(this.lblPendientesTitulo);
            this.pnlPendientes.Name = "pnlPendientes";
            this.pnlPendientes.Size = new System.Drawing.Size(900, 480);
            this.pnlPendientes.TabIndex = 3;
            //
            // lblPendientesTitulo
            //
            this.lblPendientesTitulo.AutoSize = true;
            this.lblPendientesTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPendientesTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblPendientesTitulo.Name = "lblPendientesTitulo";
            this.lblPendientesTitulo.Size = new System.Drawing.Size(260, 20);
            this.lblPendientesTitulo.TabIndex = 0;
            this.lblPendientesTitulo.Text = "Solicitudes pendientes de aprobar";
            //
            // lvPendientes
            //
            this.lvPendientes.Columns.Add(this.colPendSolicitante);
            this.lvPendientes.Columns.Add(this.colPendInicio);
            this.lvPendientes.Columns.Add(this.colPendFin);
            this.lvPendientes.Columns.Add(this.colPendDias);
            this.lvPendientes.FullRowSelect = true;
            this.lvPendientes.GridLines = true;
            this.lvPendientes.OwnerDraw = true;
            this.lvPendientes.Location = new System.Drawing.Point(0, 30);
            this.lvPendientes.MultiSelect = false;
            this.lvPendientes.Name = "lvPendientes";
            this.lvPendientes.Size = new System.Drawing.Size(900, 380);
            this.lvPendientes.TabIndex = 1;
            this.lvPendientes.UseCompatibleStateImageBehavior = false;
            this.lvPendientes.View = System.Windows.Forms.View.Details;
            this.lvPendientes.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListView_DrawColumnHeader);
            this.lvPendientes.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListView_DrawItem);
            this.lvPendientes.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListView_DrawSubItem);
            //
            // colPendSolicitante
            //
            this.colPendSolicitante.Text = "Solicitante";
            this.colPendSolicitante.Width = 220;
            //
            // colPendInicio
            //
            this.colPendInicio.Text = "Inicio";
            this.colPendInicio.Width = 120;
            //
            // colPendFin
            //
            this.colPendFin.Text = "Fin";
            this.colPendFin.Width = 120;
            //
            // colPendDias
            //
            this.colPendDias.Text = "Días";
            this.colPendDias.Width = 80;
            //
            // btnAprobar (bien por debajo de la tabla, con 30px de margen)
            //
            this.btnAprobar.BackColor = System.Drawing.Color.FromArgb(220, 245, 220);
            this.btnAprobar.Location = new System.Drawing.Point(0, 430);
            this.btnAprobar.Name = "btnAprobar";
            this.btnAprobar.Size = new System.Drawing.Size(160, 40);
            this.btnAprobar.TabIndex = 2;
            this.btnAprobar.Text = "Aprobar";
            this.btnAprobar.UseVisualStyleBackColor = false;
            this.btnAprobar.Click += new System.EventHandler(this.btnAprobar_Click);
            //
            // btnDenegar
            //
            this.btnDenegar.BackColor = System.Drawing.Color.FromArgb(250, 220, 220);
            this.btnDenegar.Location = new System.Drawing.Point(170, 430);
            this.btnDenegar.Name = "btnDenegar";
            this.btnDenegar.Size = new System.Drawing.Size(160, 40);
            this.btnDenegar.TabIndex = 3;
            this.btnDenegar.Text = "Denegar";
            this.btnDenegar.UseVisualStyleBackColor = false;
            this.btnDenegar.Click += new System.EventHandler(this.btnDenegar_Click);
            //
            // UcVacaciones
            //
            this.Controls.Add(this.flpContenedor);
            this.Name = "UcVacaciones";
            this.Size = new System.Drawing.Size(1020, 1000);
            this.flpContenedor.ResumeLayout(false);
            this.flpContenedor.PerformLayout();
            this.pnlSolicitud.ResumeLayout(false);
            this.pnlSolicitud.PerformLayout();
            this.pnlMisSolicitudes.ResumeLayout(false);
            this.pnlPendientes.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.FlowLayoutPanel flpContenedor;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlSolicitud;
        private System.Windows.Forms.Label lblDiasDisponibles;
        private System.Windows.Forms.MonthCalendar mcSolicitar;
        private System.Windows.Forms.Button btnSolicitar;
        private System.Windows.Forms.Panel pnlMisSolicitudes;
        private System.Windows.Forms.Label lblMisSolicitudesTitulo;
        private System.Windows.Forms.ListView lvMisSolicitudes;
        private System.Windows.Forms.ColumnHeader colMisInicio;
        private System.Windows.Forms.ColumnHeader colMisFin;
        private System.Windows.Forms.ColumnHeader colMisDias;
        private System.Windows.Forms.ColumnHeader colMisEstado;
        private System.Windows.Forms.Panel pnlPendientes;
        private System.Windows.Forms.Label lblPendientesTitulo;
        private System.Windows.Forms.ListView lvPendientes;
        private System.Windows.Forms.ColumnHeader colPendSolicitante;
        private System.Windows.Forms.ColumnHeader colPendInicio;
        private System.Windows.Forms.ColumnHeader colPendFin;
        private System.Windows.Forms.ColumnHeader colPendDias;
        private System.Windows.Forms.Button btnAprobar;
        private System.Windows.Forms.Button btnDenegar;
    }
}
