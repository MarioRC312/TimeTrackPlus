namespace TimeTrackPlus.Presentacion
{
    partial class UcFichaje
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
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.btnFichar = new System.Windows.Forms.Button();
            this.lvHistorial = new System.Windows.Forms.ListView();
            this.colFecha = new System.Windows.Forms.ColumnHeader();
            this.colEntrada = new System.Windows.Forms.ColumnHeader();
            this.colSalida = new System.Windows.Forms.ColumnHeader();
            this.colHoras = new System.Windows.Forms.ColumnHeader();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.timerRevision = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(40, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(120, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Mis fichajes";
            //
            // lblEstado
            //
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEstado.Location = new System.Drawing.Point(40, 70);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(200, 19);
            this.lblEstado.TabIndex = 1;
            this.lblEstado.Text = "Comprobando estado...";
            //
            // btnFichar
            //
            this.btnFichar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnFichar.Location = new System.Drawing.Point(40, 100);
            this.btnFichar.Name = "btnFichar";
            this.btnFichar.Size = new System.Drawing.Size(200, 45);
            this.btnFichar.TabIndex = 2;
            this.btnFichar.Text = "Fichar entrada";
            this.btnFichar.UseVisualStyleBackColor = true;
            this.btnFichar.Click += new System.EventHandler(this.btnFichar_Click);
            //
            // lblHistorial
            //
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.Location = new System.Drawing.Point(40, 175);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(130, 20);
            this.lblHistorial.TabIndex = 3;
            this.lblHistorial.Text = "Historial reciente";
            //
            // lvHistorial
            //
            this.lvHistorial.Columns.Add(this.colFecha);
            this.lvHistorial.Columns.Add(this.colEntrada);
            this.lvHistorial.Columns.Add(this.colSalida);
            this.lvHistorial.Columns.Add(this.colHoras);
            this.lvHistorial.FullRowSelect = true;
            this.lvHistorial.GridLines = true;
            this.lvHistorial.OwnerDraw = true;
            this.lvHistorial.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lvHistorial.Location = new System.Drawing.Point(40, 205);
            this.lvHistorial.Name = "lvHistorial";
            this.lvHistorial.Size = new System.Drawing.Size(870, 450);
            this.lvHistorial.TabIndex = 4;
            this.lvHistorial.UseCompatibleStateImageBehavior = false;
            this.lvHistorial.View = System.Windows.Forms.View.Details;
            this.lvHistorial.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.lvHistorial_DrawColumnHeader);
            this.lvHistorial.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.lvHistorial_DrawItem);
            this.lvHistorial.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.lvHistorial_DrawSubItem);
            //
            // colFecha
            //
            this.colFecha.Text = "Fecha";
            this.colFecha.Width = 100;
            //
            // colEntrada
            //
            this.colEntrada.Text = "Entrada";
            this.colEntrada.Width = 100;
            //
            // colSalida
            //
            this.colSalida.Text = "Salida";
            this.colSalida.Width = 100;
            //
            // colHoras
            //
            this.colHoras.Text = "Horas trabajadas";
            this.colHoras.Width = 130;
            //
            // UcFichaje
            //
            this.Controls.Add(this.lvHistorial);
            this.Controls.Add(this.lblHistorial);
            this.Controls.Add(this.btnFichar);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UcFichaje";
            this.Size = new System.Drawing.Size(950, 700);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnFichar;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.ListView lvHistorial;
        private System.Windows.Forms.ColumnHeader colFecha;
        private System.Windows.Forms.ColumnHeader colEntrada;
        private System.Windows.Forms.ColumnHeader colSalida;
        private System.Windows.Forms.ColumnHeader colHoras;
        private System.Windows.Forms.Timer timerRevision;
    }
}
