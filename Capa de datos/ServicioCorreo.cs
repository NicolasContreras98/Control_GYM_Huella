using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Control_Gym.Capa_de_datos
{
    public static class ServicioCorreo
    {
        private const string CorreoRemitente = "control.software.tucuman@gmail.com";
        private const string NombreRemitente = "Control Gym - Soporte";

        // Pega aquí localmente la Contraseña de Aplicación de 16 caracteres generada en Google
        private const string PasswordAplicacion = "hjdc lqnm jxhg zqhs";

        public static async Task EnviarCodigoRecuperacionAsync(string emailDestino, string nombreUsuario, string codigo)
        {
            // Forzar TLS 1.2 en .NET Framework para evitar el error de infracción de protocolo con Gmail
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var mensaje = new MailMessage())
            {
                mensaje.From = new MailAddress(CorreoRemitente, NombreRemitente);
                mensaje.To.Add(emailDestino.Trim());
                mensaje.Subject = "🔐 Código de recuperación de contraseña - Control Gym";
                mensaje.IsBodyHtml = true;
                mensaje.Body = $@"
                    <div style='font-family: Segoe UI, Arial, sans-serif; max-width: 480px; margin: 0 auto; padding: 24px; border: 1px solid #e2e8f0; border-radius: 10px; background-color: #ffffff;'>
                        <h2 style='color: #1e293b; margin-top: 0;'>🔑 Recuperación de Contraseña</h2>
                        <p style='color: #334155; font-size: 15px;'>Hola <strong>{nombreUsuario}</strong>,</p>
                        <p style='color: #334155; font-size: 14px;'>Recibimos una solicitud para restablecer tu clave de acceso en <strong>Control Gym</strong>. Ingresa el siguiente código en el sistema (válido por 10 minutos):</p>
                        <div style='font-size: 30px; font-weight: bold; letter-spacing: 8px; text-align: center; padding: 16px; background-color: #f1f5f9; color: #2563eb; border-radius: 8px; margin: 20px 0;'>
                            {codigo}
                        </div>
                        <p style='color: #64748b; font-size: 12px; margin-bottom: 0;'>Si no solicitaste este cambio, puedes ignorar este correo de forma segura.<br/>Enviado por <strong>Control Software Tucumán</strong>.</p>
                    </div>";

                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(CorreoRemitente, PasswordAplicacion.Replace(" ", ""));
                    smtp.Timeout = 15000;

                    await smtp.SendMailAsync(mensaje);
                }
            }
        }
    }
}