namespace Suntravel.Services.EmailServices.DTOs
{
    /// <summary>
    /// DTO para archivos adjuntos de email
    /// </summary>
    public class EmailAttachment
    {
        /// <summary>
        /// Ruta del archivo temporal
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Nombre original del archivo
        /// </summary>
        public string OriginalFileName { get; set; } = string.Empty;

        /// <summary>
        /// Tipo MIME del archivo
        /// </summary>
        public string MimeType { get; set; } = string.Empty;
    }
}
