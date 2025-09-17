using Microsoft.AspNetCore.Http;

namespace Suntravel.Endpoint.EmailEndpoints.EmailRequest
{
    /// <summary>
    /// DTO para envío de correo con archivo adjunto
    /// </summary>
    public class SendEmailWithAttachmentRequest
    {
        /// <summary>
        /// Nombre del destinatario
        /// </summary>
        public string ToName { get; set; } = string.Empty;

        /// <summary>
        /// Email del destinatario
        /// </summary>
        public string ToEmail { get; set; } = string.Empty;

        /// <summary>
        /// Asunto del correo
        /// </summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>
        /// Mensaje personalizado
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Archivo adjunto
        /// </summary>
        public IFormFile? Attachment { get; set; }
    }
}
