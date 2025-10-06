using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Navistar.Model.common.DTO;

namespace Navistar.Utils.Core
{
    public class EmailNotificacion
    {
        private readonly SmtpSettings _smtp;
        public EmailNotificacion(IOptions<SmtpSettings> smtpSettings)
        {
            _smtp = smtpSettings.Value;
        }
        public void sendSimpleEmailTest()
        {
            SmtpClient smtpClient = new SmtpClient(_smtp.Host, _smtp.Port);
            MailMessage message = new MailMessage();
            message.From = new MailAddress(_smtp.From, _smtp.DisplayName);
            message.To.Add("Alfonso.Leonardo@navistar.com");
            //message.To.Add("Alfonso.Leonardo@navistar.com");

            message.Subject = "testEmail";
            message.Body = "Prueba para el envio de email";

            message.IsBodyHtml = true;
            smtpClient.EnableSsl = false;
            smtpClient.UseDefaultCredentials = true;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            //smtpClient.Credentials = new NetworkCredential(_smtp.From, _smtp.Password);
            smtpClient.Credentials = new NetworkCredential("Alfonso.Leonardo@navistar.com", "N4v1st@r2024");
            try
            {
                smtpClient.Send(message);
            }
            catch (ExcelException ex)
            {

            }
            smtpClient.Dispose();

        }
        public void sendSimpleEmail(string to, string asunto, string cuerpo)
        {
            SmtpClient _smtpClient = createCliente();
            MailMessage _message = createMailMessage(asunto, cuerpo);
            string[] emails = to.Split(';');
            foreach (string email in emails)
            {
                _message.To.Add(email);
            }

            try
            {
                _smtpClient.Send(_message);
            }
            catch (ExcelException ex)
            {

            }
            _smtpClient.Dispose();
        }

        public void sendMailWithAttachmentToPayment(string asunto, string cuerpo, string rutaArchivo, string emails)
        {
            SmtpClient _smtpClient = createCliente();
            MailMessage _message = createMailMessage(asunto, cuerpo);
            string[] emailsTo = emails.Trim().Length > 0 ? emails.Split(';') : _smtp.NotificacionPagoTo.Split(';');

            foreach (string email in emailsTo)
            {
                _message.To.Add(email);
            }

            if (FileUtility.ExisteArchivo(rutaArchivo))
            {
                var adjunto = new Attachment(rutaArchivo);
                _message.Attachments.Add(adjunto);
            }

            try
            {
                _smtpClient.Send(_message);
            }
            catch (ExcelException ex)
            {

            }
            _smtpClient.Dispose();
        }

        public void sendMailWithAttachment(string to, string asunto, string cuerpo, string rutaArchivo)
        {
            SmtpClient _smtpClient = createCliente();
            MailMessage _message = createMailMessage(asunto, cuerpo);
            string[] emails = to.Split(';');

            foreach (string email in emails)
            {
                _message.To.Add(email);
            }

            if (FileUtility.ExisteArchivo(rutaArchivo))
            {
                var adjunto = new Attachment(rutaArchivo);
                _message.Attachments.Add(adjunto);
            }

            try
            {
                _smtpClient.Send(_message);
            }
            catch (ExcelException ex)
            {

            }
            _smtpClient.Dispose();
        }

        private SmtpClient createCliente()
        {
            SmtpClient _smtpClient = new SmtpClient(_smtp.Host, _smtp.Port);
            _smtpClient.UseDefaultCredentials = true;
            _smtpClient.EnableSsl = _smtp.EnableSsl;
            _smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            _smtpClient.Credentials = new NetworkCredential(_smtp.Email, _smtp.Password);
            return _smtpClient;
        }

        private MailMessage createMailMessage(string asunto, string body)
        {
            MailMessage _message = new MailMessage();
            _message.From = new MailAddress(_smtp.From, _smtp.DisplayName);
            _message.Subject = asunto;
            _message.Body = body;
            _message.IsBodyHtml = true;
            return _message;
        }
    }
}
