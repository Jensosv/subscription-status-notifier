using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace MyConApp
{
    internal class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string subject, string body, string customerName)
        {
            var emailSettings = _configuration.GetSection("EmailSettings");

            var smtpHost = emailSettings["SmtpHost"] ?? throw new InvalidOperationException("EmailSettings:SmtpHost no está configurado.");
            var smtpPort = int.Parse(emailSettings["SmtpPort"] ?? "587");
            var smtpUser = emailSettings["SmtpUser"] ?? throw new InvalidOperationException("EmailSettings:SmtpUser no está configurado.");
            var smtpPassword = emailSettings["SmtpPassword"] ?? throw new InvalidOperationException("EmailSettings:SmtpPassword no está configurado.");
            var senderEmail = emailSettings["SenderEmail"] ?? smtpUser;
            var recipientEmailsString = emailSettings["RecipientEmails"] ?? string.Empty;

            var recipientEmails = recipientEmailsString.Split(',', StringSplitOptions.RemoveEmptyEntries);

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(smtpUser, smtpPassword)
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail),
                Subject = subject,
                Body = $@"
                <!DOCTYPE html>
                <html lang='es'>
                    <head>
                        <meta charset='UTF-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                        <title>{subject}</title>
                        <style>
                            body {{
                                font-family: Arial, sans-serif;
                                line-height: 1.6;
                                background-color: #F4F4F4;
                                padding: 20px;
                                color: #333;
                            }}
                            h2 {{
                                color: #2E7D32;
                            }}
                            p {{
                                margin: 10px 0;
                            }}
                        </style>
                    </head>
                    <body>
                        <h2>{subject}</h2>
                        <p>{body}</p>
                        <p>Registro consultado: <b>{customerName}</b></p>
                    </body>
                </html>",
                IsBodyHtml = true
            };

            foreach (var email in recipientEmails)
            {
                var trimmedEmail = email.Trim();
                if (!string.IsNullOrWhiteSpace(trimmedEmail))
                {
                    mailMessage.To.Add(trimmedEmail);
                }
            }

            if (mailMessage.To.Count == 0)
            {
                Console.WriteLine("No se encontraron destinatarios configurados en EmailSettings:RecipientEmails.");
                return;
            }

            try
            {
                await client.SendMailAsync(mailMessage);
                Console.WriteLine("Correo enviado exitosamente.");
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"Error al enviar correo: {ex.StatusCode}");
                Console.WriteLine($"Mensaje del error: {ex.Message}");
            }
        }
    }
}
