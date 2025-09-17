using Microsoft.AspNetCore.Http;

namespace Suntravel.Endpoint.EmailEndpoints.EmailRequest
{
    /// <summary>
    /// DTO para envío de datos de solicitud por correo
    /// </summary>
    public class SendRequestDataEmailRequest
    {
        /// <summary>
        /// ID de la solicitud a enviar
        /// </summary>
        public int RequestId { get; set; }

        /// <summary>
        /// Lista de correos de destino (correos de la empresa)
        /// </summary>
        public List<string> ToEmails { get; set; } = new List<string>();

        /// <summary>
        /// Asunto personalizado del correo (opcional)
        /// </summary>
        public string? CustomSubject { get; set; }

        /// <summary>
        /// Mensaje adicional personalizado (opcional)
        /// </summary>
        public string? CustomMessage { get; set; }

        /// <summary>
        /// Archivos adjuntos adicionales (opcional)
        /// </summary>
        public List<IFormFile>? AdditionalAttachments { get; set; }
    }
}
