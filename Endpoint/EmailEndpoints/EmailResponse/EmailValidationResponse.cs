namespace Suntravel.Endpoint.EmailEndpoints.EmailResponse
{
    /// <summary>
    /// Response DTO para validación de configuración de email
    /// </summary>
    public class EmailValidationResponse
    {
        /// <summary>
        /// Indica si la configuración es válida
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado de la validación
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Detalles de la configuración validada
        /// </summary>
        public EmailConfigurationDetails Configuration { get; set; } = new();

        /// <summary>
        /// Timestamp de la validación
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Detalles de la configuración de email
    /// </summary>
    public class EmailConfigurationDetails
    {
        /// <summary>
        /// Host SMTP configurado
        /// </summary>
        public string SmtpHost { get; set; } = string.Empty;

        /// <summary>
        /// Puerto SMTP configurado
        /// </summary>
        public int SmtpPort { get; set; }

        /// <summary>
        /// Usuario configurado
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Email de la empresa configurado
        /// </summary>
        public string CompanyEmail { get; set; } = string.Empty;

        /// <summary>
        /// Indica si usa SSL
        /// </summary>
        public bool UseSSL { get; set; }
    }
}
