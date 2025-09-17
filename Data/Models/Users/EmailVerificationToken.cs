using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suntravel.Data.Models.Users
{
    /// <summary>
    /// Modelo para tokens de verificación de email
    /// </summary>
    public class EmailVerificationToken
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// ID del usuario asociado al token
        /// </summary>
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        /// <summary>
        /// Token único para verificación
        /// </summary>
        [Required]
        [StringLength(255)]
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de creación del token
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Fecha de expiración del token (por defecto 24 horas)
        /// </summary>
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(24);

        /// <summary>
        /// Indica si el token ha sido usado
        /// </summary>
        public bool IsUsed { get; set; } = false;

        /// <summary>
        /// Fecha en que se usó el token
        /// </summary>
        public DateTime? UsedAt { get; set; }

        /// <summary>
        /// Indica si el token ha expirado
        /// </summary>
        [NotMapped]
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;

        /// <summary>
        /// Indica si el token es válido (no usado y no expirado)
        /// </summary>
        [NotMapped]
        public bool IsValid => !IsUsed && !IsExpired;
    }
}
