using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.AuthEndpoints.AuthRequest
{
    /// <summary>
    /// Request DTO para verificación de email
    /// </summary>
    public class VerifyEmailRequest
    {
        /// <summary>
        /// Token de verificación recibido por email
        /// </summary>
        [Required(ErrorMessage = "El token de verificación es requerido")]
        [StringLength(255, ErrorMessage = "El token no puede exceder los 255 caracteres")]
        public string Token { get; set; } = string.Empty;
    }
}
