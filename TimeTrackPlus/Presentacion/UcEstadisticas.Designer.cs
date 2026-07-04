namespace TimeTrackPlus.Presentacion
{
    partial class UcEstadisticas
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

            this.pnlPersonal = new System.Windows.Forms.Panel();
            this.lblHorasTitulo = new System.Windows.Forms.Label();
            this.pnlChartHoras = new System.Windows.Forms.Panel();
            this.lblResumenVacTitulo = new System.Windows.Forms.Label();
            this.lvResumenVacaciones = new System.Windows.Forms.ListView();
            this.colVacDisponibles = new System.Windows.Forms.ColumnHeader();
            this.colVacUsados = new System.Windows.Forms.ColumnHeader();
            this.colVacPendientes = new System.Windows.Forms.ColumnHeader();
            this.colVacDenegados = new System.Windows.Forms.ColumnHeader();

            this.pnlEmpresa = new System.Windows.Forms.Panel();

            this.pnlColRanking = new System.Windows.Forms.Panel();
            this.lblRankingTitulo = new System.Windows.Forms.Label();
            this.pnlChartRanking = new System.Windows.Forms.Panel();
            this.lvRanking = new System.Windows.Forms.ListView();
            this.colRankEmpleado = new System.Windows.Forms.ColumnHeader();
            this.colRankHoras = new System.Windows.Forms.ColumnHeader();

            this.pnlColVacaciones = new System.Windows.Forms.Panel();
            this.lblVacEmpresaTitulo = new System.Windows.Forms.Label();
            this.pnlChartVacEmpresa = new System.Windows.Forms.Panel();
            this.lvVacEmpresaRecientes = new System.Windows.Forms.ListView();
            this.colVacEmpSolicitante = new System.Windows.Forms.ColumnHeader();
            this.colVacEmpInicio = new System.Windows.Forms.ColumnHeader();
            this.colVacEmpFin = new System.Windows.Forms.ColumnHeader();
            this.colVacEmpEstado = new System.Windows.Forms.ColumnHeader();

            this.lblCierresTitulo = new System.Windows.Forms.Label();
            this.lvCierresAutomaticos = new System.Windows.Forms.ListView();
            this.colCierreEmpleado = new System.Windows.Forms.ColumnHeader();
            this.colCierreFecha = new System.Windows.Forms.ColumnHeader();
            this.colCierreEntrada = new System.Windows.Forms.ColumnHeader();
            this.colCierreSalida = new System.Windows.Forms.ColumnHeader();

            this.flpContenedor.SuspendLayout();
            this.pnlPersonal.SuspendLayout();
            this.pnlEmpresa.SuspendLayout();
            this.pnlColRanking.SuspendLayout();
            this.pnlColVacaciones.SuspendLayout();
            this.SuspendLayout();
            //
            // flpContenedor
            //
            this.flpContenedor.AutoScroll = true;
            this.flpContenedor.Controls.Add(this.lblTitulo);
            this.flpContenedor.Controls.Add(this.pnlPersonal);
            this.flpContenedor.Controls.Add(this.pnlEmpresa);
            this.flpContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpContenedor.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpContenedor.Location = new System.Drawing.Point(0, 0);
            this.flpContenedor.Name = "flpContenedor";
            this.flpContenedor.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.flpContenedor.Size = new System.Drawing.Size(1020, 760);
            this.flpContenedor.TabIndex = 0;
            this.flpContenedor.WrapContents = false;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(150, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Estadísticas";
            //
            // ===== BLOQUE PERSONAL (Empleado / Resp) =====
            //
            this.pnlPersonal.Controls.Add(this.lvResumenVacaciones);
            this.pnlPersonal.Controls.Add(this.lblResumenVacTitulo);
            this.pnlPersonal.Controls.Add(this.pnlChartHoras);
            this.pnlPersonal.Controls.Add(this.lblHorasTitulo);
            this.pnlPersonal.Name = "pnlPersonal";
            this.pnlPersonal.Size = new System.Drawing.Size(640, 480);
            this.pnlPersonal.TabIndex = 1;
            //
            // lblHorasTitulo
            //
            this.lblHorasTitulo.AutoSize = true;
            this.lblHorasTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHorasTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblHorasTitulo.Name = "lblHorasTitulo";
            this.lblHorasTitulo.Size = new System.Drawing.Size(260, 20);
            this.lblHorasTitulo.TabIndex = 0;
            this.lblHorasTitulo.Text = "Horas trabajadas (últimas semanas)";
            //
            // pnlChartHoras (aquí se inserta el gráfico por código)
            //
            this.pnlChartHoras.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChartHoras.Location = new System.Drawing.Point(0, 30);
            this.pnlChartHoras.Name = "pnlChartHoras";
            this.pnlChartHoras.Size = new System.Drawing.Size(640, 250);
            this.pnlChartHoras.TabIndex = 1;
            //
            // lblResumenVacTitulo
            //
            this.lblResumenVacTitulo.AutoSize = true;
            this.lblResumenVacTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResumenVacTitulo.Location = new System.Drawing.Point(0, 300);
            this.lblResumenVacTitulo.Name = "lblResumenVacTitulo";
            this.lblResumenVacTitulo.Size = new System.Drawing.Size(220, 20);
            this.lblResumenVacTitulo.TabIndex = 2;
            this.lblResumenVacTitulo.Text = "Resumen de vacaciones (este año)";
            //
            // lvResumenVacaciones
            //
            this.lvResumenVacaciones.Columns.Add(this.colVacDisponibles);
            this.lvResumenVacaciones.Columns.Add(this.colVacUsados);
            this.lvResumenVacaciones.Columns.Add(this.colVacPendientes);
            this.lvResumenVacaciones.Columns.Add(this.colVacDenegados);
            this.lvResumenVacaciones.FullRowSelect = true;
            this.lvResumenVacaciones.GridLines = true;
            this.lvResumenVacaciones.OwnerDraw = true;
            this.lvResumenVacaciones.Location = new System.Drawing.Point(0, 330);
            this.lvResumenVacaciones.Name = "lvResumenVacaciones";
            this.lvResumenVacaciones.Size = new System.Drawing.Size(640, 60);
            this.lvResumenVacaciones.TabIndex = 3;
            this.lvResumenVacaciones.UseCompatibleStateImageBehavior = false;
            this.lvResumenVacaciones.View = System.Windows.Forms.View.Details;
            this.lvResumenVacaciones.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListView_DrawColumnHeader);
            this.lvResumenVacaciones.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListView_DrawItem);
            this.lvResumenVacaciones.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListView_DrawSubItem);
            //
            // colVacDisponibles
            //
            this.colVacDisponibles.Text = "Disponibles";
            this.colVacDisponibles.Width = 150;
            //
            // colVacUsados
            //
            this.colVacUsados.Text = "Usados";
            this.colVacUsados.Width = 150;
            //
            // colVacPendientes
            //
            this.colVacPendientes.Text = "Pendientes";
            this.colVacPendientes.Width = 150;
            //
            // colVacDenegados
            //
            this.colVacDenegados.Text = "Denegados";
            this.colVacDenegados.Width = 150;
            //
            // ===== BLOQUE EMPRESA (Admin) =====
            // Dos columnas lado a lado (Ranking | Vacaciones de empresa) y,
            // debajo, a todo lo ancho, los cierres automáticos.
            //
            this.pnlEmpresa.Controls.Add(this.lvCierresAutomaticos);
            this.pnlEmpresa.Controls.Add(this.lblCierresTitulo);
            this.pnlEmpresa.Controls.Add(this.pnlColVacaciones);
            this.pnlEmpresa.Controls.Add(this.pnlColRanking);
            this.pnlEmpresa.Name = "pnlEmpresa";
            this.pnlEmpresa.Size = new System.Drawing.Size(960, 720);
            this.pnlEmpresa.TabIndex = 2;
            //
            // pnlColRanking (columna izquierda)
            //
            this.pnlColRanking.Controls.Add(this.lvRanking);
            this.pnlColRanking.Controls.Add(this.pnlChartRanking);
            this.pnlColRanking.Controls.Add(this.lblRankingTitulo);
            this.pnlColRanking.Location = new System.Drawing.Point(0, 0);
            this.pnlColRanking.Name = "pnlColRanking";
            this.pnlColRanking.Size = new System.Drawing.Size(460, 420);
            this.pnlColRanking.TabIndex = 0;
            //
            // lblRankingTitulo
            //
            this.lblRankingTitulo.AutoSize = true;
            this.lblRankingTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRankingTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblRankingTitulo.Name = "lblRankingTitulo";
            this.lblRankingTitulo.Size = new System.Drawing.Size(260, 20);
            this.lblRankingTitulo.TabIndex = 0;
            this.lblRankingTitulo.Text = "Horas trabajadas por empleado (mes actual)";
            //
            // pnlChartRanking
            //
            this.pnlChartRanking.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChartRanking.Location = new System.Drawing.Point(0, 30);
            this.pnlChartRanking.Name = "pnlChartRanking";
            this.pnlChartRanking.Size = new System.Drawing.Size(460, 200);
            this.pnlChartRanking.TabIndex = 1;
            //
            // lvRanking
            //
            this.lvRanking.Columns.Add(this.colRankEmpleado);
            this.lvRanking.Columns.Add(this.colRankHoras);
            this.lvRanking.FullRowSelect = true;
            this.lvRanking.GridLines = true;
            this.lvRanking.OwnerDraw = true;
            this.lvRanking.Location = new System.Drawing.Point(0, 240);
            this.lvRanking.Name = "lvRanking";
            this.lvRanking.Size = new System.Drawing.Size(460, 180);
            this.lvRanking.TabIndex = 2;
            this.lvRanking.UseCompatibleStateImageBehavior = false;
            this.lvRanking.View = System.Windows.Forms.View.Details;
            this.lvRanking.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListView_DrawColumnHeader);
            this.lvRanking.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListView_DrawItem);
            this.lvRanking.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListView_DrawSubItem);
            //
            // colRankEmpleado
            //
            this.colRankEmpleado.Text = "Empleado";
            this.colRankEmpleado.Width = 260;
            //
            // colRankHoras
            //
            this.colRankHoras.Text = "Horas trabajadas";
            this.colRankHoras.Width = 150;
            //
            // pnlColVacaciones (columna derecha)
            //
            this.pnlColVacaciones.Controls.Add(this.lvVacEmpresaRecientes);
            this.pnlColVacaciones.Controls.Add(this.pnlChartVacEmpresa);
            this.pnlColVacaciones.Controls.Add(this.lblVacEmpresaTitulo);
            this.pnlColVacaciones.Location = new System.Drawing.Point(500, 0);
            this.pnlColVacaciones.Name = "pnlColVacaciones";
            this.pnlColVacaciones.Size = new System.Drawing.Size(460, 420);
            this.pnlColVacaciones.TabIndex = 1;
            //
            // lblVacEmpresaTitulo
            //
            this.lblVacEmpresaTitulo.AutoSize = true;
            this.lblVacEmpresaTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVacEmpresaTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblVacEmpresaTitulo.Name = "lblVacEmpresaTitulo";
            this.lblVacEmpresaTitulo.Size = new System.Drawing.Size(260, 20);
            this.lblVacEmpresaTitulo.TabIndex = 0;
            this.lblVacEmpresaTitulo.Text = "Vacaciones de la empresa";
            //
            // pnlChartVacEmpresa
            //
            this.pnlChartVacEmpresa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChartVacEmpresa.Location = new System.Drawing.Point(0, 30);
            this.pnlChartVacEmpresa.Name = "pnlChartVacEmpresa";
            this.pnlChartVacEmpresa.Size = new System.Drawing.Size(460, 200);
            this.pnlChartVacEmpresa.TabIndex = 1;
            //
            // lvVacEmpresaRecientes
            //
            this.lvVacEmpresaRecientes.Columns.Add(this.colVacEmpSolicitante);
            this.lvVacEmpresaRecientes.Columns.Add(this.colVacEmpInicio);
            this.lvVacEmpresaRecientes.Columns.Add(this.colVacEmpFin);
            this.lvVacEmpresaRecientes.Columns.Add(this.colVacEmpEstado);
            this.lvVacEmpresaRecientes.FullRowSelect = true;
            this.lvVacEmpresaRecientes.GridLines = true;
            this.lvVacEmpresaRecientes.OwnerDraw = true;
            this.lvVacEmpresaRecientes.Location = new System.Drawing.Point(0, 240);
            this.lvVacEmpresaRecientes.Name = "lvVacEmpresaRecientes";
            this.lvVacEmpresaRecientes.Size = new System.Drawing.Size(460, 180);
            this.lvVacEmpresaRecientes.TabIndex = 2;
            this.lvVacEmpresaRecientes.UseCompatibleStateImageBehavior = false;
            this.lvVacEmpresaRecientes.View = System.Windows.Forms.View.Details;
            this.lvVacEmpresaRecientes.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListView_DrawColumnHeader);
            this.lvVacEmpresaRecientes.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListView_DrawItem);
            this.lvVacEmpresaRecientes.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListView_DrawSubItem);
            //
            // colVacEmpSolicitante
            //
            this.colVacEmpSolicitante.Text = "Solicitante";
            this.colVacEmpSolicitante.Width = 140;
            //
            // colVacEmpInicio
            //
            this.colVacEmpInicio.Text = "Inicio";
            this.colVacEmpInicio.Width = 90;
            //
            // colVacEmpFin
            //
            this.colVacEmpFin.Text = "Fin";
            this.colVacEmpFin.Width = 90;
            //
            // colVacEmpEstado
            //
            this.colVacEmpEstado.Text = "Estado";
            this.colVacEmpEstado.Width = 100;
            //
            // lblCierresTitulo (a todo lo ancho, debajo de las dos columnas)
            //
            this.lblCierresTitulo.AutoSize = true;
            this.lblCierresTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCierresTitulo.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.lblCierresTitulo.Location = new System.Drawing.Point(0, 450);
            this.lblCierresTitulo.Name = "lblCierresTitulo";
            this.lblCierresTitulo.Size = new System.Drawing.Size(400, 20);
            this.lblCierresTitulo.TabIndex = 2;
            this.lblCierresTitulo.Text = "Cierres automáticos por superar las 12h";
            //
            // lvCierresAutomaticos
            //
            this.lvCierresAutomaticos.Columns.Add(this.colCierreEmpleado);
            this.lvCierresAutomaticos.Columns.Add(this.colCierreFecha);
            this.lvCierresAutomaticos.Columns.Add(this.colCierreEntrada);
            this.lvCierresAutomaticos.Columns.Add(this.colCierreSalida);
            this.lvCierresAutomaticos.FullRowSelect = true;
            this.lvCierresAutomaticos.GridLines = true;
            this.lvCierresAutomaticos.OwnerDraw = true;
            this.lvCierresAutomaticos.Location = new System.Drawing.Point(0, 480);
            this.lvCierresAutomaticos.Name = "lvCierresAutomaticos";
            this.lvCierresAutomaticos.Size = new System.Drawing.Size(960, 220);
            this.lvCierresAutomaticos.TabIndex = 3;
            this.lvCierresAutomaticos.UseCompatibleStateImageBehavior = false;
            this.lvCierresAutomaticos.View = System.Windows.Forms.View.Details;
            this.lvCierresAutomaticos.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListView_DrawColumnHeader);
            this.lvCierresAutomaticos.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListView_DrawItem);
            this.lvCierresAutomaticos.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListView_DrawSubItem);
            //
            // colCierreEmpleado
            //
            this.colCierreEmpleado.Text = "Empleado";
            this.colCierreEmpleado.Width = 260;
            //
            // colCierreFecha
            //
            this.colCierreFecha.Text = "Fecha";
            this.colCierreFecha.Width = 120;
            //
            // colCierreEntrada
            //
            this.colCierreEntrada.Text = "Entrada";
            this.colCierreEntrada.Width = 120;
            //
            // colCierreSalida
            //
            this.colCierreSalida.Text = "Salida (auto)";
            this.colCierreSalida.Width = 120;
            //
            // UcEstadisticas
            //
            this.Controls.Add(this.flpContenedor);
            this.Name = "UcEstadisticas";
            this.Size = new System.Drawing.Size(1020, 760);
            this.flpContenedor.ResumeLayout(false);
            this.flpContenedor.PerformLayout();
            this.pnlPersonal.ResumeLayout(false);
            this.pnlPersonal.PerformLayout();
            this.pnlEmpresa.ResumeLayout(false);
            this.pnlEmpresa.PerformLayout();
            this.pnlColRanking.ResumeLayout(false);
            this.pnlColRanking.PerformLayout();
            this.pnlColVacaciones.ResumeLayout(false);
            this.pnlColVacaciones.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.FlowLayoutPanel flpContenedor;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Panel pnlPersonal;
        private System.Windows.Forms.Label lblHorasTitulo;
        private System.Windows.Forms.Panel pnlChartHoras;
        private System.Windows.Forms.Label lblResumenVacTitulo;
        private System.Windows.Forms.ListView lvResumenVacaciones;
        private System.Windows.Forms.ColumnHeader colVacDisponibles;
        private System.Windows.Forms.ColumnHeader colVacUsados;
        private System.Windows.Forms.ColumnHeader colVacPendientes;
        private System.Windows.Forms.ColumnHeader colVacDenegados;

        private System.Windows.Forms.Panel pnlEmpresa;

        private System.Windows.Forms.Panel pnlColRanking;
        private System.Windows.Forms.Label lblRankingTitulo;
        private System.Windows.Forms.Panel pnlChartRanking;
        private System.Windows.Forms.ListView lvRanking;
        private System.Windows.Forms.ColumnHeader colRankEmpleado;
        private System.Windows.Forms.ColumnHeader colRankHoras;

        private System.Windows.Forms.Panel pnlColVacaciones;
        private System.Windows.Forms.Label lblVacEmpresaTitulo;
        private System.Windows.Forms.Panel pnlChartVacEmpresa;
        private System.Windows.Forms.ListView lvVacEmpresaRecientes;
        private System.Windows.Forms.ColumnHeader colVacEmpSolicitante;
        private System.Windows.Forms.ColumnHeader colVacEmpInicio;
        private System.Windows.Forms.ColumnHeader colVacEmpFin;
        private System.Windows.Forms.ColumnHeader colVacEmpEstado;

        private System.Windows.Forms.Label lblCierresTitulo;
        private System.Windows.Forms.ListView lvCierresAutomaticos;
        private System.Windows.Forms.ColumnHeader colCierreEmpleado;
        private System.Windows.Forms.ColumnHeader colCierreFecha;
        private System.Windows.Forms.ColumnHeader colCierreEntrada;
        private System.Windows.Forms.ColumnHeader colCierreSalida;
    }
}
