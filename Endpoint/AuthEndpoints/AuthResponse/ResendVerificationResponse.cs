namespace Suntravel.Endpoint.AuthEndpoints.AuthResponse
{
    /// <summary>
    /// Response DTO para reenvío de email de verificación
    /// </summary>
    public class ResendVerificationResponse
    {
        /// <summary>
        /// Indica si el reenvío fue exitoso
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Indica si el usuario ya estaba verificado
        /// </summary>
        public bool AlreadyVerified { get; set; }
    }
}
