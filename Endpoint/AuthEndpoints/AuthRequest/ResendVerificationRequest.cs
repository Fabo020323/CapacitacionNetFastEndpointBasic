using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.AuthEndpoints.AuthRequest
{
    /// <summary>
    /// Request DTO para reenvío de email de verificación
    /// </summary>
    public class ResendVerificationRequest
    {
        /// <summary>
        /// Email del usuario para reenviar verificación
        /// </summary>
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; } = string.Empty;
    }
}
