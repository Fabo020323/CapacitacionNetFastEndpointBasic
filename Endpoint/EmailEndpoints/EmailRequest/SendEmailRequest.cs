using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.EmailEndpoints.EmailRequest
{
    /// <summary>
    /// Request DTO para envío de email simple
    /// </summary>
    public class SendEmailRequest
    {

        /// <summary>
        /// Nombre del destinatario
        /// </summary>
        [Required(ErrorMessage = "El nombre del destinatario es requerido")]
        public string ToName { get; set; } = string.Empty;

        /// <summary>
        /// Email del destinatario
        /// </summary>
        [Required(ErrorMessage = "El email del destinatario es requerido")]
        [EmailAddress(ErrorMessage = "El formato del email del destinatario no es válido")]
        public string ToEmail { get; set; } = string.Empty;

        /// <summary>
        /// Asunto del correo
        /// </summary>
        [Required(ErrorMessage = "El asunto del correo es requerido")]
        public string Subject { get; set; } = string.Empty;

        /// <summary>
        /// Cuerpo del mensaje en texto plano
        /// </summary>
        public string Body { get; set; } = string.Empty;

        /// <summary>
        /// Cuerpo del mensaje en HTML
        /// </summary>
        public string HtmlBody { get; set; } = string.Empty;

        /// <summary>
        /// Lista de rutas de archivos adjuntos
        /// </summary>
        public List<string> Attachments { get; set; } = new List<string>();
    }
}
