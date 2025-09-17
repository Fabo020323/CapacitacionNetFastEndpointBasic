namespace Utils.Options
{
    /// <summary>
    /// Opciones de configuración para el servicio de email
    /// </summary>
    public class EmailOptions
    {
        /// <summary>
        /// Host del servidor SMTP
        /// </summary>
        public string SmtpHost { get; set; } = string.Empty;

        /// <summary>
        /// Puerto del servidor SMTP
        /// </summary>
        public int SmtpPort { get; set; } = 465;

        /// <summary>
        /// Host del servidor IMAP
        /// </summary>
        public string ImapHost { get; set; } = string.Empty;

        /// <summary>
        /// Puerto del servidor IMAP
        /// </summary>
        public int ImapPort { get; set; } = 993;

        /// <summary>
        /// Usuario para autenticación SMTP/IMAP
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña para autenticación SMTP/IMAP
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Email de la empresa para envío de correos
        /// </summary>
        public string CompanyEmail { get; set; } = string.Empty;

        /// <summary>
        /// Lista de emails de soporte para notificaciones
        /// </summary>
        public List<string> SupportEmails { get; set; } = new List<string>();

        /// <summary>
        /// Email para unsubscribe de listas
        /// </summary>
        public string UnsubscribeEmail { get; set; } = string.Empty;

        /// <summary>
        /// Indica si se debe usar SSL/TLS
        /// </summary>
        public bool UseSsl { get; set; } = true;

        /// <summary>
        /// Indica si se deben agregar headers anti-spam
        /// </summary>
        public bool EnableAntiSpamHeaders { get; set; } = true;

        /// <summary>
        /// Timeout para operaciones de email en segundos
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;
    }
}