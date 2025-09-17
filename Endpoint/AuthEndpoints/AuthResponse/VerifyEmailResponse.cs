namespace Suntravel.Endpoint.AuthEndpoints.AuthResponse
{
    /// <summary>
    /// Response DTO para verificación de email
    /// </summary>
    public class VerifyEmailResponse
    {
        /// <summary>
        /// Indica si la verificación fue exitosa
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

        /// <summary>
        /// Nombre del usuario verificado
        /// </summary>
        public string? UserName { get; set; }
    }
}
