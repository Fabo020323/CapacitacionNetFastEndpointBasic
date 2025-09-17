namespace Suntravel.Endpoint.EmailEndpoints.EmailResponse
{
    /// <summary>
    /// Response DTO para operaciones de email
    /// </summary>
    public class EmailOperationResponse
    {
        /// <summary>
        /// Indica si la operación fue exitosa
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp de la operación
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Detalles adicionales (opcional)
        /// </summary>
        public string? Details { get; set; }
    }
}
