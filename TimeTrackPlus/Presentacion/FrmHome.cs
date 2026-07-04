using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using TimeTrackPlus.Modelos;

namespace TimeTrackPlus.Presentacion
{
    /// <summary>
    /// Pantalla principal tras el login: barra lateral con el menú y logo,
    /// y un panel de contenido donde se va cargando cada sección
    /// (Inicio, Mis fichajes, Mis vacaciones, Estadísticas, Administración,
    /// Configuración) según el botón que se pulse.
    /// </summary>
    public partial class FrmHome : Form
    {
        private readonly Usuario _usuarioActual;

        /// <summary>
        /// True si el cierre de esta ventana viene de pulsar "Cerrar sesión"
        /// (Program.cs debe volver a mostrar el login). Si es false, el
        /// cierre viene de la X de la ventana y la aplicación debe salir.
        /// </summary>
        public bool SolicitoCierreSesion { get; private set; }

        public FrmHome(Usuario usuarioActual)
        {
            _usuarioActual = usuarioActual;
            InitializeComponent();
            CargarLogo();

            pnlLogoMedio.Resize += (s, e) => CentrarLogo();
            CentrarLogo();

            // El apartado "Administración" solo debe verse si el usuario es Admin.
            btnAdministracion.Visible = _usuarioActual.EsAdmin;

            btnInicio.Click += (s, e) => MostrarInicio();
            btnMisFichajes.Click += (s, e) => MostrarControl(new UcFichaje(_usuarioActual));
            btnMisVacaciones.Click += (s, e) => MostrarControl(new UcVacaciones(_usuarioActual));
            btnEstadisticas.Click += (s, e) => MostrarControl(new UcEstadisticas(_usuarioActual));
            btnAdministracion.Click += (s, e) => MostrarControl(new UcAdministracion(_usuarioActual));
            btnConfiguracion.Click += (s, e) => MostrarControl(new UcConfiguracion(_usuarioActual));
            btnCerrarSesion.Click += BtnCerrarSesion_Click;

            MostrarInicio();
        }

        /// <summary>
        /// Centra el logo (tamaño fijo) dentro del hueco libre de la barra
        /// lateral, en vez de dejarlo pegado a un borde.
        /// </summary>
        private void CentrarLogo()
        {
            picLogo.Location = new Point(
                Math.Max(0, (pnlLogoMedio.ClientSize.Width - picLogo.Width) / 2),
                Math.Max(0, (pnlLogoMedio.ClientSize.Height - picLogo.Height) / 2));
        }

        /// <summary>
        /// Carga el logo desde /Recursos/logo.png (se copia junto al .exe
        /// gracias al csproj). Si por lo que sea no está el archivo, la app
        /// sigue funcionando igual, simplemente sin logo.
        /// </summary>
        private void CargarLogo()
        {
            try
            {
                string ruta = Path.Combine(AppContext.BaseDirectory, "Recursos", "logo.png");
                if (File.Exists(ruta))
                    picLogo.Image = Image.FromFile(ruta);
            }
            catch
            {
                // El logo es decorativo: si falla la carga, no merece la
                // pena interrumpir al usuario con un aviso por esto.
            }
        }

        private void BtnCerrarSesion_Click(object sender, System.EventArgs e)
        {
            var respuesta = MessageBox.Show(
                "¿Seguro que quieres cerrar sesión? Esto no ficha tu salida, solo te desloguea de la aplicación.",
                "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            SolicitoCierreSesion = true;
            Close();
        }

        private void MostrarInicio()
        {
            MostrarControl(new UcInicio(
                _usuarioActual,
                irAFichaje: () => MostrarControl(new UcFichaje(_usuarioActual)),
                irAVacaciones: () => MostrarControl(new UcVacaciones(_usuarioActual))));
        }

        /// <summary>
        /// Reemplaza el contenido del panel gris por el control indicado.
        /// Los siguientes módulos (Vacaciones, Administración...) solo
        /// necesitan llamar a este mismo método con su propio UserControl.
        /// </summary>
        private void MostrarControl(UserControl control)
        {
            panelContenido.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(control);
        }
    }
}
