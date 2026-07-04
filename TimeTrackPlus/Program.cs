using System;
using System.Windows.Forms;
using TimeTrackPlus.Modelos;
using TimeTrackPlus.Presentacion;

namespace TimeTrackPlus
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Bucle login -> home -> (cerrar sesión) -> login -> home -> ...
            // Cada Application.Run se queda bloqueado hasta que esa ventana
            // concreta se cierra; así no quedan formularios ocultos vivos
            // en memoria como pasaba antes con Hide()/Show().
            while (true)
            {
                Usuario usuarioAutenticado;

                using (var frmLogin = new FrmLogin())
                {
                    Application.Run(frmLogin);
                    usuarioAutenticado = frmLogin.UsuarioAutenticado;
                }

                // Se cerró el login sin autenticarse (la X de la ventana): salir.
                if (usuarioAutenticado == null)
                    return;

                using (var frmHome = new FrmHome(usuarioAutenticado))
                {
                    Application.Run(frmHome);

                    // Se cerró FrmHome con la X (no con "Cerrar sesión"): salir.
                    if (!frmHome.SolicitoCierreSesion)
                        return;
                }

                // "Cerrar sesión" pulsado: el bucle vuelve a mostrar el login.
            }
        }
    }
}
