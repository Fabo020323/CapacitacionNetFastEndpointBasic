using System.ComponentModel.DataAnnotations;

namespace Suntravel.Data.Models.Users
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        public string? PhoneNumber { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;
        public bool EmailVerified { get; set; } = false;
        
        // Relaciones
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        
        // Propiedades calculadas
        public string FullName => $"{FirstName} {LastName}";
    }
}