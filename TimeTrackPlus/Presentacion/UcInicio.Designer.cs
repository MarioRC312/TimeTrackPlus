namespace TimeTrackPlus.Presentacion
{
    partial class UcInicio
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
            this.lblSaludo = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.flpCards = new System.Windows.Forms.FlowLayoutPanel();

            this.cardFichaje = new System.Windows.Forms.Panel();
            this.accentFichaje = new System.Windows.Forms.Panel();
            this.lblFichajeTitulo = new System.Windows.Forms.Label();
            this.lblFichajeValor = new System.Windows.Forms.Label();
            this.btnFicharRapido = new System.Windows.Forms.Button();
            this.linkFichaje = new System.Windows.Forms.LinkLabel();

            this.cardVacaciones = new System.Windows.Forms.Panel();
            this.accentVacaciones = new System.Windows.Forms.Panel();
            this.lblVacacionesTitulo = new System.Windows.Forms.Label();
            this.lblVacacionesValor = new System.Windows.Forms.Label();
            this.lblVacacionesSubtitulo = new System.Windows.Forms.Label();
            this.linkVacaciones = new System.Windows.Forms.LinkLabel();

            this.cardPendientes = new System.Windows.Forms.Panel();
            this.accentPendientes = new System.Windows.Forms.Panel();
            this.lblPendientesTitulo = new System.Windows.Forms.Label();
            this.lblPendientesValor = new System.Windows.Forms.Label();
            this.linkPendientes = new System.Windows.Forms.LinkLabel();

            this.cardCierres = new System.Windows.Forms.Panel();
            this.accentCierres = new System.Windows.Forms.Panel();
            this.lblCierresTitulo = new System.Windows.Forms.Label();
            this.lblCierresValor = new System.Windows.Forms.Label();
            this.lblCierresSubtitulo = new System.Windows.Forms.Label();

            this.flpCards.SuspendLayout();
            this.cardFichaje.SuspendLayout();
            this.cardVacaciones.SuspendLayout();
            this.cardPendientes.SuspendLayout();
            this.cardCierres.SuspendLayout();
            this.SuspendLayout();
            //
            // lblSaludo
            //
            this.lblSaludo.AutoSize = true;
            this.lblSaludo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblSaludo.Location = new System.Drawing.Point(35, 30);
            this.lblSaludo.Name = "lblSaludo";
            this.lblSaludo.Size = new System.Drawing.Size(300, 41);
            this.lblSaludo.TabIndex = 0;
            this.lblSaludo.Text = "Hola";
            //
            // lblFecha
            //
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(110, 110, 110);
            this.lblFecha.Location = new System.Drawing.Point(37, 78);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(100, 20);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha";
            //
            // flpCards (tamaño y posición reales los calcula Reflow() en tiempo de ejecución)
            //
            this.flpCards.AutoSize = true;
            this.flpCards.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpCards.Controls.Add(this.cardFichaje);
            this.flpCards.Controls.Add(this.cardVacaciones);
            this.flpCards.Controls.Add(this.cardPendientes);
            this.flpCards.Controls.Add(this.cardCierres);
            this.flpCards.Location = new System.Drawing.Point(30, 120);
            this.flpCards.Name = "flpCards";
            this.flpCards.Size = new System.Drawing.Size(340, 260);
            this.flpCards.TabIndex = 2;
            this.flpCards.WrapContents = true;
            //
            // ===== TARJETA: Fichaje (todos) =====
            //
            this.cardFichaje.BackColor = System.Drawing.Color.FromArgb(224, 242, 250);
            this.cardFichaje.Controls.Add(this.linkFichaje);
            this.cardFichaje.Controls.Add(this.btnFicharRapido);
            this.cardFichaje.Controls.Add(this.lblFichajeValor);
            this.cardFichaje.Controls.Add(this.lblFichajeTitulo);
            this.cardFichaje.Controls.Add(this.accentFichaje);
            this.cardFichaje.Margin = new System.Windows.Forms.Padding(0, 0, 24, 24);
            this.cardFichaje.Name = "cardFichaje";
            this.cardFichaje.Size = new System.Drawing.Size(320, 230);
            this.cardFichaje.TabIndex = 0;
            //
            // accentFichaje (franja de color superior)
            //
            this.accentFichaje.BackColor = System.Drawing.Color.FromArgb(40, 130, 200);
            this.accentFichaje.Dock = System.Windows.Forms.DockStyle.Top;
            this.accentFichaje.Height = 8;
            this.accentFichaje.Name = "accentFichaje";
            this.accentFichaje.TabIndex = 4;
            //
            // lblFichajeTitulo
            //
            this.lblFichajeTitulo.AutoSize = true;
            this.lblFichajeTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFichajeTitulo.Location = new System.Drawing.Point(24, 30);
            this.lblFichajeTitulo.Name = "lblFichajeTitulo";
            this.lblFichajeTitulo.Size = new System.Drawing.Size(120, 21);
            this.lblFichajeTitulo.TabIndex = 0;
            this.lblFichajeTitulo.Text = "🕐 Fichaje de hoy";
            //
            // lblFichajeValor
            //
            this.lblFichajeValor.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFichajeValor.Location = new System.Drawing.Point(24, 65);
            this.lblFichajeValor.Name = "lblFichajeValor";
            this.lblFichajeValor.Size = new System.Drawing.Size(270, 50);
            this.lblFichajeValor.TabIndex = 1;
            this.lblFichajeValor.Text = "Cargando...";
            //
            // btnFicharRapido
            //
            this.btnFicharRapido.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFicharRapido.Location = new System.Drawing.Point(24, 130);
            this.btnFicharRapido.Name = "btnFicharRapido";
            this.btnFicharRapido.Size = new System.Drawing.Size(270, 38);
            this.btnFicharRapido.TabIndex = 2;
            this.btnFicharRapido.Text = "Fichar";
            this.btnFicharRapido.UseVisualStyleBackColor = true;
            this.btnFicharRapido.Click += new System.EventHandler(this.btnFicharRapido_Click);
            //
            // linkFichaje
            //
            this.linkFichaje.AutoSize = true;
            this.linkFichaje.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.linkFichaje.Location = new System.Drawing.Point(24, 185);
            this.linkFichaje.Name = "linkFichaje";
            this.linkFichaje.Size = new System.Drawing.Size(110, 17);
            this.linkFichaje.TabIndex = 3;
            this.linkFichaje.TabStop = true;
            this.linkFichaje.Text = "Ver mi historial →";
            //
            // ===== TARJETA: Vacaciones (Empleado/Resp) =====
            //
            this.cardVacaciones.BackColor = System.Drawing.Color.FromArgb(237, 231, 246);
            this.cardVacaciones.Controls.Add(this.linkVacaciones);
            this.cardVacaciones.Controls.Add(this.lblVacacionesSubtitulo);
            this.cardVacaciones.Controls.Add(this.lblVacacionesValor);
            this.cardVacaciones.Controls.Add(this.lblVacacionesTitulo);
            this.cardVacaciones.Controls.Add(this.accentVacaciones);
            this.cardVacaciones.Margin = new System.Windows.Forms.Padding(0, 0, 24, 24);
            this.cardVacaciones.Name = "cardVacaciones";
            this.cardVacaciones.Size = new System.Drawing.Size(320, 230);
            this.cardVacaciones.TabIndex = 1;
            //
            // accentVacaciones
            //
            this.accentVacaciones.BackColor = System.Drawing.Color.FromArgb(126, 87, 194);
            this.accentVacaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.accentVacaciones.Height = 8;
            this.accentVacaciones.Name = "accentVacaciones";
            this.accentVacaciones.TabIndex = 4;
            //
            // lblVacacionesTitulo
            //
            this.lblVacacionesTitulo.AutoSize = true;
            this.lblVacacionesTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblVacacionesTitulo.Location = new System.Drawing.Point(24, 30);
            this.lblVacacionesTitulo.Name = "lblVacacionesTitulo";
            this.lblVacacionesTitulo.Size = new System.Drawing.Size(100, 21);
            this.lblVacacionesTitulo.TabIndex = 0;
            this.lblVacacionesTitulo.Text = "🌴 Vacaciones";
            //
            // lblVacacionesValor
            //
            this.lblVacacionesValor.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
            this.lblVacacionesValor.Location = new System.Drawing.Point(24, 60);
            this.lblVacacionesValor.Name = "lblVacacionesValor";
            this.lblVacacionesValor.Size = new System.Drawing.Size(130, 60);
            this.lblVacacionesValor.TabIndex = 1;
            this.lblVacacionesValor.Text = "-";
            //
            // lblVacacionesSubtitulo
            //
            this.lblVacacionesSubtitulo.AutoSize = true;
            this.lblVacacionesSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVacacionesSubtitulo.Location = new System.Drawing.Point(24, 122);
            this.lblVacacionesSubtitulo.Name = "lblVacacionesSubtitulo";
            this.lblVacacionesSubtitulo.Size = new System.Drawing.Size(170, 17);
            this.lblVacacionesSubtitulo.TabIndex = 2;
            this.lblVacacionesSubtitulo.Text = "días disponibles / 20 este año";
            //
            // linkVacaciones
            //
            this.linkVacaciones.AutoSize = true;
            this.linkVacaciones.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.linkVacaciones.Location = new System.Drawing.Point(24, 185);
            this.linkVacaciones.Name = "linkVacaciones";
            this.linkVacaciones.Size = new System.Drawing.Size(140, 17);
            this.linkVacaciones.TabIndex = 3;
            this.linkVacaciones.TabStop = true;
            this.linkVacaciones.Text = "Solicitar / ver más →";
            //
            // ===== TARJETA: Pendientes de aprobar (Admin) =====
            //
            this.cardPendientes.BackColor = System.Drawing.Color.FromArgb(255, 243, 205);
            this.cardPendientes.Controls.Add(this.linkPendientes);
            this.cardPendientes.Controls.Add(this.lblPendientesValor);
            this.cardPendientes.Controls.Add(this.lblPendientesTitulo);
            this.cardPendientes.Controls.Add(this.accentPendientes);
            this.cardPendientes.Margin = new System.Windows.Forms.Padding(0, 0, 24, 24);
            this.cardPendientes.Name = "cardPendientes";
            this.cardPendientes.Size = new System.Drawing.Size(320, 230);
            this.cardPendientes.TabIndex = 2;
            //
            // accentPendientes
            //
            this.accentPendientes.BackColor = System.Drawing.Color.FromArgb(224, 168, 0);
            this.accentPendientes.Dock = System.Windows.Forms.DockStyle.Top;
            this.accentPendientes.Height = 8;
            this.accentPendientes.Name = "accentPendientes";
            this.accentPendientes.TabIndex = 3;
            //
            // lblPendientesTitulo
            //
            this.lblPendientesTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPendientesTitulo.Location = new System.Drawing.Point(24, 30);
            this.lblPendientesTitulo.Name = "lblPendientesTitulo";
            this.lblPendientesTitulo.Size = new System.Drawing.Size(270, 44);
            this.lblPendientesTitulo.TabIndex = 0;
            this.lblPendientesTitulo.Text = "🔔 Vacaciones pendientes de aprobar";
            //
            // lblPendientesValor
            //
            this.lblPendientesValor.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
            this.lblPendientesValor.Location = new System.Drawing.Point(24, 82);
            this.lblPendientesValor.Name = "lblPendientesValor";
            this.lblPendientesValor.Size = new System.Drawing.Size(130, 60);
            this.lblPendientesValor.TabIndex = 1;
            this.lblPendientesValor.Text = "-";
            //
            // linkPendientes
            //
            this.linkPendientes.AutoSize = true;
            this.linkPendientes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.linkPendientes.Location = new System.Drawing.Point(24, 185);
            this.linkPendientes.Name = "linkPendientes";
            this.linkPendientes.Size = new System.Drawing.Size(75, 17);
            this.linkPendientes.TabIndex = 2;
            this.linkPendientes.TabStop = true;
            this.linkPendientes.Text = "Revisar →";
            //
            // ===== TARJETA: Cierres automáticos (Admin) =====
            //
            this.cardCierres.BackColor = System.Drawing.Color.FromArgb(224, 247, 233);
            this.cardCierres.Controls.Add(this.lblCierresSubtitulo);
            this.cardCierres.Controls.Add(this.lblCierresValor);
            this.cardCierres.Controls.Add(this.lblCierresTitulo);
            this.cardCierres.Controls.Add(this.accentCierres);
            this.cardCierres.Margin = new System.Windows.Forms.Padding(0, 0, 24, 24);
            this.cardCierres.Name = "cardCierres";
            this.cardCierres.Size = new System.Drawing.Size(320, 230);
            this.cardCierres.TabIndex = 3;
            //
            // accentCierres
            //
            this.accentCierres.BackColor = System.Drawing.Color.FromArgb(40, 160, 100);
            this.accentCierres.Dock = System.Windows.Forms.DockStyle.Top;
            this.accentCierres.Height = 8;
            this.accentCierres.Name = "accentCierres";
            this.accentCierres.TabIndex = 3;
            //
            // lblCierresTitulo
            //
            this.lblCierresTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCierresTitulo.Location = new System.Drawing.Point(24, 30);
            this.lblCierresTitulo.Name = "lblCierresTitulo";
            this.lblCierresTitulo.Size = new System.Drawing.Size(270, 21);
            this.lblCierresTitulo.TabIndex = 0;
            this.lblCierresTitulo.Text = "⚠ Cierres automáticos (30 días)";
            //
            // lblCierresValor
            //
            this.lblCierresValor.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
            this.lblCierresValor.Location = new System.Drawing.Point(24, 60);
            this.lblCierresValor.Name = "lblCierresValor";
            this.lblCierresValor.Size = new System.Drawing.Size(130, 60);
            this.lblCierresValor.TabIndex = 1;
            this.lblCierresValor.Text = "-";
            //
            // lblCierresSubtitulo
            //
            this.lblCierresSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCierresSubtitulo.Location = new System.Drawing.Point(24, 125);
            this.lblCierresSubtitulo.Name = "lblCierresSubtitulo";
            this.lblCierresSubtitulo.Size = new System.Drawing.Size(270, 60);
            this.lblCierresSubtitulo.TabIndex = 2;
            this.lblCierresSubtitulo.Text = "jornadas cerradas solas por superar las 12h. Revisa Estadísticas para el detalle.";
            //
            // UcInicio
            //
            this.BackColor = System.Drawing.Color.FromArgb(238, 238, 238);
            this.Controls.Add(this.flpCards);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblSaludo);
            this.Name = "UcInicio";
            this.Size = new System.Drawing.Size(960, 560);
            this.flpCards.ResumeLayout(false);
            this.cardFichaje.ResumeLayout(false);
            this.cardFichaje.PerformLayout();
            this.cardVacaciones.ResumeLayout(false);
            this.cardVacaciones.PerformLayout();
            this.cardPendientes.ResumeLayout(false);
            this.cardPendientes.PerformLayout();
            this.cardCierres.ResumeLayout(false);
            this.cardCierres.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblSaludo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.FlowLayoutPanel flpCards;

        private System.Windows.Forms.Panel cardFichaje;
        private System.Windows.Forms.Panel accentFichaje;
        private System.Windows.Forms.Label lblFichajeTitulo;
        private System.Windows.Forms.Label lblFichajeValor;
        private System.Windows.Forms.Button btnFicharRapido;
        private System.Windows.Forms.LinkLabel linkFichaje;

        private System.Windows.Forms.Panel cardVacaciones;
        private System.Windows.Forms.Panel accentVacaciones;
        private System.Windows.Forms.Label lblVacacionesTitulo;
        private System.Windows.Forms.Label lblVacacionesValor;
        private System.Windows.Forms.Label lblVacacionesSubtitulo;
        private System.Windows.Forms.LinkLabel linkVacaciones;

        private System.Windows.Forms.Panel cardPendientes;
        private System.Windows.Forms.Panel accentPendientes;
        private System.Windows.Forms.Label lblPendientesTitulo;
        private System.Windows.Forms.Label lblPendientesValor;
        private System.Windows.Forms.LinkLabel linkPendientes;

        private System.Windows.Forms.Panel cardCierres;
        private System.Windows.Forms.Panel accentCierres;
        private System.Windows.Forms.Label lblCierresTitulo;
        private System.Windows.Forms.Label lblCierresValor;
        private System.Windows.Forms.Label lblCierresSubtitulo;
    }
}
