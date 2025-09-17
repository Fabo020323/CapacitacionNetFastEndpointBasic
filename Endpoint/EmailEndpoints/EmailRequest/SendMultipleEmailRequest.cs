using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.EmailEndpoints.EmailRequest
{
    /// <summary>
    /// Request DTO para envío de email a múltiples destinatarios
    /// </summary>
    public class SendMultipleEmailRequest
    {

        /// <summary>
        /// Nombre genérico para los destinatarios
        /// </summary>
        [Required(ErrorMessage = "El nombre de los destinatarios es requerido")]
        public string ToName { get; set; } = string.Empty;

        /// <summary>
        /// Lista de emails de destinatarios
        /// </summary>
        [Required(ErrorMessage = "Debe especificar al menos un destinatario")]
        [MinLength(1, ErrorMessage = "Debe especificar al menos un destinatario")]
        public List<string> ToEmails { get; set; } = new List<string>();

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
