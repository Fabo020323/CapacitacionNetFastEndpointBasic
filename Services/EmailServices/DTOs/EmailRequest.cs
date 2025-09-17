namespace Suntravel.Services.EmailServices.DTOs
{
    /// <summary>
    /// DTO para solicitudes de envío de correo electrónico
    /// </summary>
    public class EmailRequest
    {
        /// <summary>
        /// Nombre del remitente
        /// </summary>
        public string FromName { get; set; } = string.Empty;

        /// <summary>
        /// Email del remitente
        /// </summary>
        public string FromEmail { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del destinatario
        /// </summary>
        public string ToName { get; set; } = string.Empty;

        /// <summary>
        /// Email del destinatario
        /// </summary>
        public string ToEmail { get; set; } = string.Empty;

        /// <summary>
        /// Lista de emails de destinatarios (para envío múltiple)
        /// </summary>
        public List<string> ToEmails { get; set; } = new List<string>();

        /// <summary>
        /// Asunto del correo
        /// </summary>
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
        /// Lista de rutas de archivos adjuntos (para compatibilidad hacia atrás)
        /// </summary>
        public List<string> Attachments { get; set; } = new List<string>();

        /// <summary>
        /// Lista de archivos adjuntos con metadatos
        /// </summary>
        public List<EmailAttachment> AttachmentFiles { get; set; } = new List<EmailAttachment>();

        /// <summary>
        /// Indica si el envío es a múltiples destinatarios
        /// </summary>
        public bool IsMultipleRecipients => ToEmails.Any();

        /// <summary>
        /// Indica si el mensaje tiene contenido HTML
        /// </summary>
        public bool IsHtml => !string.IsNullOrEmpty(HtmlBody);
    }
}
