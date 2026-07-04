using System;
using System.Windows.Forms;
using TimeTrackPlus.Comun;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Negocio;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Dashboard de "Inicio": saludo + tarjetas con lo más relevante del
    /// día. Todo el mundo ve fichaje; Empleado/Resp ven además sus
    /// vacaciones disponibles; el Admin ve en su lugar los avisos de
    /// gestión (solicitudes pendientes y cierres automáticos).
    /// Los callbacks permiten saltar directamente a la pestaña
    /// correspondiente al pulsar el enlace de cada tarjeta.
    /// El bloque completo (saludo + tarjetas) se centra solo según el
    /// tamaño disponible, ver <see cref="Reflow"/>.
    /// </summary>
    public partial class UcInicio : UserControl
    {
        private readonly Usuario _usuarioActual;
        private readonly FichajeServicio _fichajeServicio = new FichajeServicio();
        private readonly VacacionServicio _vacacionServicio = new VacacionServicio();
        private readonly Action _irAFichaje;
        private readonly Action _irAVacaciones;

        public UcInicio(Usuario usuarioActual, Action irAFichaje, Action irAVacaciones)
        {
            _usuarioActual = usuarioActual;
            _irAFichaje = irAFichaje;
            _irAVacaciones = irAVacaciones;
            InitializeComponent();

            lblSaludo.Text = $"{ObtenerSaludoSegunHora()}, {_usuarioActual.Nombre}";
            lblFecha.Text = ObtenerFechaFormateada();

            cardVacaciones.Visible = !_usuarioActual.EsAdmin;
            cardPendientes.Visible = _usuarioActual.EsAdmin;
            cardCierres.Visible = _usuarioActual.EsAdmin;

            linkFichaje.Click += (s, e) => _irAFichaje?.Invoke();
            linkVacaciones.Click += (s, e) => _irAVacaciones?.Invoke();
            linkPendientes.Click += (s, e) => _irAVacaciones?.Invoke();

            Resize += (s, e) => Reflow();
            Load += (s, e) => { CargarDatos(); Reflow(); };

            Reflow();
        }

        private void btnFicharRapido_Click(object sender, EventArgs e)
        {
            btnFicharRapido.Enabled = false;
            try
            {
                var estadoAnterior = _fichajeServicio.ObtenerEstadoActual(_usuarioActual.IdUsuario);
                var estado = _fichajeServicio.Fichar(_usuarioActual.IdUsuario);
                PintarEstadoFichaje(estado);

                var accion = estadoAnterior.JornadaAbierta ? "salida" : "entrada";
                MessageBox.Show($"Fichaje de {accion} registrado a las {DateTime.Now:HH:mm}.",
                    "Fichaje registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AppException ex)
            {
                MessageBox.Show(ex.Message, "No se ha podido fichar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Ha ocurrido un error inesperado al fichar. Inténtalo de nuevo.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnFicharRapido.Enabled = true;
            }
        }

        /// <summary>
        /// Carga cada tarjeta por separado: si una falla no bloquea las
        /// demás, y el error se muestra dentro de la propia tarjeta en vez
        /// de con un MessageBox (aquí no hay ninguna acción explícita del
        /// usuario que justifique interrumpirle con un popup).
        /// </summary>
        private void CargarDatos()
        {
            try
            {
                var estado = _fichajeServicio.ObtenerEstadoActual(_usuarioActual.IdUsuario);
                PintarEstadoFichaje(estado);
            }
            catch (AppException)
            {
                lblFichajeValor.Text = "No se ha podido cargar";
                btnFicharRapido.Enabled = false;
            }

            if (!_usuarioActual.EsAdmin)
            {
                try
                {
                    var resumen = _vacacionServicio.ObtenerResumen(_usuarioActual.IdUsuario);
                    lblVacacionesValor.Text = resumen.DiasDisponibles.ToString();
                }
                catch (AppException)
                {
                    lblVacacionesValor.Text = "—";
                }
            }

            if (_usuarioActual.EsAdmin)
            {
                try
                {
                    int pendientes = _vacacionServicio.ObtenerPendientesParaAprobar(_usuarioActual).Count;
                    lblPendientesValor.Text = pendientes.ToString();
                    cardPendientes.BackColor = pendientes > 0
                        ? System.Drawing.Color.FromArgb(255, 243, 205)
                        : System.Drawing.Color.FromArgb(240, 240, 240);
                    accentPendientes.BackColor = pendientes > 0
                        ? System.Drawing.Color.FromArgb(224, 168, 0)
                        : System.Drawing.Color.FromArgb(180, 180, 180);
                }
                catch (AppException)
                {
                    lblPendientesValor.Text = "—";
                }

                try
                {
                    int cierres = _fichajeServicio.ObtenerCierresAutomaticosRecientes().Count;
                    lblCierresValor.Text = cierres.ToString();
                    cardCierres.BackColor = cierres > 0
                        ? System.Drawing.Color.FromArgb(255, 224, 224)
                        : System.Drawing.Color.FromArgb(224, 247, 233);
                    accentCierres.BackColor = cierres > 0
                        ? System.Drawing.Color.FromArgb(200, 40, 40)
                        : System.Drawing.Color.FromArgb(40, 160, 100);
                }
                catch (AppException)
                {
                    lblCierresValor.Text = "—";
                }
            }
        }

        private void PintarEstadoFichaje(EstadoFichaje estado)
        {
            if (estado.JornadaAbierta)
            {
                lblFichajeValor.Text = $"Jornada iniciada a las {estado.HoraEntrada:hh\\:mm}";
                btnFicharRapido.Text = "Fichar salida";
                cardFichaje.BackColor = System.Drawing.Color.FromArgb(224, 247, 233);
                accentFichaje.BackColor = System.Drawing.Color.FromArgb(40, 160, 100);
            }
            else
            {
                lblFichajeValor.Text = "Aún no has fichado hoy";
                btnFicharRapido.Text = "Fichar entrada";
                cardFichaje.BackColor = System.Drawing.Color.FromArgb(224, 242, 250);
                accentFichaje.BackColor = System.Drawing.Color.FromArgb(40, 130, 200);
            }
        }

        /// <summary>
        /// Centra el bloque de saludo + tarjetas dentro del espacio
        /// disponible, tanto horizontal como verticalmente. Se llama al
        /// cargar el control y cada vez que cambia de tamaño (maximizar,
        /// redimensionar la ventana...), para no dejar hueco muerto.
        /// </summary>
        private void Reflow()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            flpCards.PerformLayout();
            int anchoCards = Math.Max(flpCards.PreferredSize.Width, 1);
            int altoCards = flpCards.PreferredSize.Height;

            const int espacioCabecera = 90;
            const int margenMinimo = 30;

            int xBloque = Math.Max(margenMinimo, (ClientSize.Width - anchoCards) / 2);
            int altoBloque = espacioCabecera + altoCards;
            int yBloque = Math.Max(margenMinimo, (ClientSize.Height - altoBloque) / 2);

            lblSaludo.Location = new System.Drawing.Point(xBloque, yBloque);
            lblFecha.Location = new System.Drawing.Point(xBloque + 2, lblSaludo.Bottom + 6);
            flpCards.Location = new System.Drawing.Point(xBloque, yBloque + espacioCabecera);
        }

        private static string ObtenerSaludoSegunHora()
        {
            int hora = DateTime.Now.Hour;
            if (hora < 6) return "Buenas noches";
            if (hora < 13) return "Buenos días";
            if (hora < 20) return "Buenas tardes";
            return "Buenas noches";
        }

        private static string ObtenerFechaFormateada()
        {
            var texto = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy",
                new System.Globalization.CultureInfo("es-ES"));
            return char.ToUpper(texto[0]) + texto.Substring(1);
        }
    }
}
