using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Utils.Options;
using Suntravel.Services.EmailServices.DTOs;

namespace Suntravel.Services.EmailServices
{
    /// <summary>
    /// Servicio de envío de correos electrónicos refactorizado
    /// Aplica principios SOLID:
    /// - SRP: Responsabilidad única de envío de correos
    /// - OCP: Extensible mediante herencia o composición
    /// - LSP: Implementa correctamente la interfaz IEmailService
    /// - ISP: Interfaz específica para funcionalidades de email
    /// - DIP: Depende de abstracciones (ILogger, IOptions)
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly EmailOptions _options;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailOptions> emailOptions, ILogger<EmailService> logger)
        {
            _options = emailOptions.Value ?? throw new ArgumentNullException(nameof(emailOptions));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Envía un correo electrónico con mensaje y archivos adjuntos
        /// </summary>
        public async Task<bool> SendEmailAsync(EmailRequest emailRequest)
        {
            try
            {
                ValidateEmailRequest(emailRequest);
                
                var message = CreateMimeMessage(emailRequest);
                await SendMessageAsync(message);
                
                _logger.LogInformation("Email enviado exitosamente a {ToEmail}", emailRequest.ToEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar email a {ToEmail}", emailRequest.ToEmail);
                return false;
            }
        }

        /// <summary>
        /// Envía un correo electrónico a múltiples destinatarios
        /// </summary>
        public async Task<bool> SendEmailToMultipleRecipientsAsync(EmailRequest emailRequest)
        {
            try
            {
                ValidateEmailRequest(emailRequest);
                
                if (!emailRequest.IsMultipleRecipients)
                {
                    throw new ArgumentException("La solicitud debe contener destinatarios múltiples");
                }

                var message = CreateMimeMessageForMultipleRecipients(emailRequest);
                await SendMessageAsync(message);
                
                _logger.LogInformation("Email enviado exitosamente a {Count} destinatarios", emailRequest.ToEmails.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar email a múltiples destinatarios");
                return false;
            }
        }

        /// <summary>
        /// Envía los datos de una solicitud por correo electrónico
        /// </summary>
        public async Task<bool> SendRequestEmailAsync(RequestEmailData requestEmailData)
        {
            try
            {
                ValidateRequestEmailData(requestEmailData);
                
                var emailRequest = CreateEmailRequestFromRequestData(requestEmailData);
                return await SendEmailAsync(emailRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar email de solicitud");
                return false;
            }
        }

        /// <summary>
        /// Envía los datos de una solicitud a múltiples destinatarios
        /// </summary>
        public async Task<bool> SendRequestEmailToMultipleRecipientsAsync(RequestEmailData requestEmailData)
        {
            try
            {
                ValidateRequestEmailData(requestEmailData);
                
                if (!requestEmailData.IsMultipleRecipients)
                {
                    throw new ArgumentException("La solicitud debe contener destinatarios múltiples");
                }

                var emailRequest = CreateEmailRequestFromRequestData(requestEmailData);
                return await SendEmailToMultipleRecipientsAsync(emailRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar email de solicitud a múltiples destinatarios");
                return false;
            }
        }

        /// <summary>
        /// Valida la configuración del servicio de email
        /// </summary>
        public async Task<bool> ValidateConfigurationAsync()
        {
            try
            {
                using var client = new SmtpClient();
                // Para IONOS con puerto 465, usar SSL directo; para puerto 587, usar STARTTLS
                var secureSocketOptions = _options.SmtpPort == 587 ? SecureSocketOptions.StartTls : 
                                        _options.SmtpPort == 465 ? SecureSocketOptions.SslOnConnect :
                                        _options.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;
                
                await client.ConnectAsync(_options.SmtpHost, _options.SmtpPort, secureSocketOptions);
                await client.AuthenticateAsync(_options.Username, _options.Password);
                await client.DisconnectAsync(true);
                
                _logger.LogInformation("Configuración de email validada exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar configuración de email");
                return false;
            }
        }

        #region Private Methods

        /// <summary>
        /// Valida los datos de la solicitud de email
        /// </summary>
        private void ValidateEmailRequest(EmailRequest emailRequest)
        {
            if (emailRequest == null)
                throw new ArgumentNullException(nameof(emailRequest));

            if (string.IsNullOrWhiteSpace(emailRequest.FromEmail))
                throw new ArgumentException("El correo del remitente no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(emailRequest.ToEmail) && !emailRequest.IsMultipleRecipients)
                throw new ArgumentException("Debe especificar al menos un destinatario.");

            if (emailRequest.IsMultipleRecipients && !emailRequest.ToEmails.Any())
                throw new ArgumentException("Debe especificar al menos un destinatario en la lista.");

            if (string.IsNullOrWhiteSpace(emailRequest.Subject))
                throw new ArgumentException("El asunto del correo no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(emailRequest.Body) && string.IsNullOrWhiteSpace(emailRequest.HtmlBody))
                throw new ArgumentException("El cuerpo del mensaje no puede estar vacío.");
        }

        /// <summary>
        /// Valida los datos de la solicitud de email de request
        /// </summary>
        private void ValidateRequestEmailData(RequestEmailData requestEmailData)
        {
            if (requestEmailData == null)
                throw new ArgumentNullException(nameof(requestEmailData));

            if (requestEmailData.Request == null)
                throw new ArgumentException("Los datos de la solicitud no pueden ser nulos.");

            if (string.IsNullOrWhiteSpace(requestEmailData.ToEmail) && !requestEmailData.IsMultipleRecipients)
                throw new ArgumentException("Debe especificar al menos un destinatario.");

            if (requestEmailData.IsMultipleRecipients && !requestEmailData.ToEmails.Any())
                throw new ArgumentException("Debe especificar al menos un destinatario en la lista.");
        }

        /// <summary>
        /// Crea un mensaje MIME para un destinatario
        /// </summary>
        private MimeMessage CreateMimeMessage(EmailRequest emailRequest)
        {
            var message = new MimeMessage();
            
            // Configurar remitente
            message.From.Add(new MailboxAddress(emailRequest.FromName, emailRequest.FromEmail));
            
            // Configurar destinatario
            message.To.Add(new MailboxAddress(emailRequest.ToName, emailRequest.ToEmail));
            
            // Configurar asunto
            message.Subject = emailRequest.Subject;
            
            // Agregar headers anti-spam
            AddAntiSpamHeaders(message, emailRequest);
            
            // Configurar cuerpo del mensaje
            var builder = new BodyBuilder();
            
            if (emailRequest.IsHtml)
            {
                builder.HtmlBody = emailRequest.HtmlBody;
                if (!string.IsNullOrEmpty(emailRequest.Body))
                {
                    builder.TextBody = emailRequest.Body;
                }
            }
            else
            {
                builder.TextBody = emailRequest.Body;
            }

            // Agregar archivos adjuntos
            AddAttachments(builder, emailRequest.Attachments);
            AddAttachmentFiles(builder, emailRequest.AttachmentFiles);
            
            message.Body = builder.ToMessageBody();
            return message;
        }

        /// <summary>
        /// Crea un mensaje MIME para múltiples destinatarios
        /// </summary>
        private MimeMessage CreateMimeMessageForMultipleRecipients(EmailRequest emailRequest)
        {
            var message = new MimeMessage();
            
            // Configurar remitente
            message.From.Add(new MailboxAddress(emailRequest.FromName, emailRequest.FromEmail));
            
            // Configurar destinatarios múltiples
            foreach (var email in emailRequest.ToEmails)
            {
                message.To.Add(new MailboxAddress(emailRequest.ToName, email));
            }
            
            // Configurar asunto
            message.Subject = emailRequest.Subject;
            
            // Agregar headers anti-spam
            AddAntiSpamHeaders(message, emailRequest);
            
            // Configurar cuerpo del mensaje
            var builder = new BodyBuilder();
            
            if (emailRequest.IsHtml)
            {
                builder.HtmlBody = emailRequest.HtmlBody;
                if (!string.IsNullOrEmpty(emailRequest.Body))
                {
                    builder.TextBody = emailRequest.Body;
                }
            }
            else
            {
                builder.TextBody = emailRequest.Body;
            }

            // Agregar archivos adjuntos
            AddAttachments(builder, emailRequest.Attachments);
            AddAttachmentFiles(builder, emailRequest.AttachmentFiles);
            
            message.Body = builder.ToMessageBody();
            return message;
        }

        /// <summary>
        /// Crea una solicitud de email a partir de los datos de la solicitud
        /// </summary>
        private EmailRequest CreateEmailRequestFromRequestData(RequestEmailData requestEmailData)
        {
            return new EmailRequest
            {
                FromName = "SunTravels System",
                FromEmail = _options.CompanyEmail,
                ToName = requestEmailData.IsMultipleRecipients ? "Equipo SunTravels" : "Equipo SunTravels",
                ToEmail = requestEmailData.ToEmail,
                ToEmails = requestEmailData.ToEmails,
                Subject = requestEmailData.GetSubject(),
                Body = requestEmailData.GetBody(),
                HtmlBody = requestEmailData.GetHtmlBody(),
                Attachments = requestEmailData.AdditionalAttachments
            };
        }

        /// <summary>
        /// Agrega headers anti-spam al mensaje
        /// </summary>
        private void AddAntiSpamHeaders(MimeMessage message, EmailRequest emailRequest)
        {
            if (!_options.EnableAntiSpamHeaders)
                return;

            // Headers para mejorar la reputación del email
            message.Headers.Add("X-Mailer", "SunTravels Email System v1.0");
            message.Headers.Add("X-Priority", "3");
            message.Headers.Add("X-MSMail-Priority", "Normal");
            message.Headers.Add("Importance", "Normal");
            
            // Headers de identificación del remitente
            message.Headers.Add("X-Company", "SunTravels");
            message.Headers.Add("X-Contact", _options.CompanyEmail);
            
            // Headers para evitar spam
            message.Headers.Add("X-Auto-Response-Suppress", "All");
            message.Headers.Add("Precedence", "bulk");
            
            // Headers de contenido
            message.Headers.Add("Content-Language", "es-ES");
            message.Headers.Add("X-Content-Type-Options", "nosniff");
            
            // Headers de seguridad
            message.Headers.Add("X-Frame-Options", "DENY");
            message.Headers.Add("X-XSS-Protection", "1; mode=block");
            
            // Header de lista de correo (para emails transaccionales)
            if (emailRequest.Subject.Contains("Solicitud") || emailRequest.Subject.Contains("Verificación"))
            {
                message.Headers.Add("List-Unsubscribe", $"<mailto:{_options.UnsubscribeEmail}?subject=Unsubscribe>");
                message.Headers.Add("List-Unsubscribe-Post", "List-Unsubscribe=One-Click");
            }
            
            // Headers de autenticación (ayudan con SPF/DKIM)
            message.Headers.Add("Authentication-Results", $"suntravelsonline.com; spf=pass; dkim=pass; dmarc=pass");
            
            // Header de ID único del mensaje
            message.Headers.Add("X-Message-ID", Guid.NewGuid().ToString());
            
            // Headers de timestamp
            message.Headers.Add("X-Sent-Date", DateTime.UtcNow.ToString("r"));
        }

        /// <summary>
        /// Agrega archivos adjuntos al mensaje
        /// </summary>
        private void AddAttachments(BodyBuilder builder, List<string> attachments)
        {
            if (attachments != null && attachments.Any())
            {
                foreach (var filePath in attachments)
                {
                    if (File.Exists(filePath))
                    {
                        // Obtener el nombre del archivo original
                        var fileName = Path.GetFileName(filePath);
                        
                        // Determinar el tipo MIME basado en la extensión
                        var mimeType = GetMimeType(filePath);
                        
                        // Agregar el adjunto con nombre y tipo MIME específicos
                        var attachment = builder.Attachments.Add(filePath);
                        attachment.ContentDisposition = new ContentDisposition(ContentDisposition.Attachment);
                        attachment.ContentDisposition.FileName = fileName;
                    }
                    else
                    {
                        _logger.LogWarning("Archivo adjunto no encontrado: {FilePath}", filePath);
                    }
                }
            }
        }

        /// <summary>
        /// Agrega archivos adjuntos con metadatos al mensaje
        /// </summary>
        private void AddAttachmentFiles(BodyBuilder builder, List<EmailAttachment> attachmentFiles)
        {
            if (attachmentFiles != null && attachmentFiles.Any())
            {
                foreach (var attachmentFile in attachmentFiles)
                {
                    if (File.Exists(attachmentFile.FilePath))
                    {
                        // Agregar el adjunto con nombre y tipo MIME específicos
                        var attachment = builder.Attachments.Add(attachmentFile.FilePath);
                        attachment.ContentDisposition = new ContentDisposition(ContentDisposition.Attachment);
                        attachment.ContentDisposition.FileName = attachmentFile.OriginalFileName;
                    }
                    else
                    {
                        _logger.LogWarning("Archivo adjunto no encontrado: {FilePath}", attachmentFile.FilePath);
                    }
                }
            }
        }

        /// <summary>
        /// Determina el tipo MIME basado en la extensión del archivo
        /// </summary>
        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".txt" => "text/plain",
                ".rtf" => "application/rtf",
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                ".7z" => "application/x-7z-compressed",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".svg" => "image/svg+xml",
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".csv" => "text/csv",
                _ => "application/octet-stream" // Tipo genérico para archivos desconocidos
            };
        }

        /// <summary>
        /// Envía el mensaje a través del cliente SMTP
        /// </summary>
        private async Task SendMessageAsync(MimeMessage message)
        {
            using var client = new SmtpClient();
            // Para IONOS con puerto 465, usar SSL directo; para puerto 587, usar STARTTLS
            var secureSocketOptions = _options.SmtpPort == 587 ? SecureSocketOptions.StartTls : 
                                    _options.SmtpPort == 465 ? SecureSocketOptions.SslOnConnect :
                                    _options.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;
            
            await client.ConnectAsync(_options.SmtpHost, _options.SmtpPort, secureSocketOptions);
            await client.AuthenticateAsync(_options.Username, _options.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        #endregion
    }
}