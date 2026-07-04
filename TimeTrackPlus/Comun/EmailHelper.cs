using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace TimeTrackPlus.Comun
{
    /// <summary>
    /// Único punto de la aplicación que sabe enviar correos. La
    /// configuración SMTP se lee de App.config (sección appSettings).
    /// </summary>
    public static class EmailHelper
    {
        public static void EnviarCodigoRecuperacion(string destinatario, string nombreDestinatario, string codigo)
        {
            try
            {
                var host = ConfigurationManager.AppSettings["SmtpHost"];
                var puerto = int.Parse(ConfigurationManager.AppSettings["SmtpPuerto"] ?? "587");
                var usuario = ConfigurationManager.AppSettings["SmtpUsuario"];
                var contrasena = ConfigurationManager.AppSettings["SmtpContrasena"];
                var usarSsl = bool.Parse(ConfigurationManager.AppSettings["SmtpUsarSsl"] ?? "true");
                var nombreRemitente = ConfigurationManager.AppSettings["SmtpNombreRemitente"] ?? "TimeTrack+";

                using var mensaje = new MailMessage
                {
                    From = new MailAddress(usuario, nombreRemitente),
                    Subject = "Código para cambiar tu contraseña - TimeTrack+",
                    Body =
                        $"Hola {nombreDestinatario},\n\n" +
                        $"Tu código para cambiar la contraseña es: {codigo}\n\n" +
                        "Caduca en 15 minutos. Si no has solicitado este cambio, ignora este mensaje.",
                    IsBodyHtml = false
                };
                mensaje.To.Add(destinatario);

                using var cliente = new SmtpClient(host, puerto)
                {
                    Credentials = new NetworkCredential(usuario, contrasena),
                    EnableSsl = usarSsl
                };

                cliente.Send(mensaje);
            }
            catch (Exception ex)
            {
                throw new AppException(
                    "No se ha podido enviar el correo. Revisa la configuración SMTP en App.config.", ex);
            }
        }
    }
}
