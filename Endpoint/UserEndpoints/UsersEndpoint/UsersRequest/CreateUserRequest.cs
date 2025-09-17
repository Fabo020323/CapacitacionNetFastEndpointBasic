using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest
{
    public class CreateUserRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
        
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required] 
        public string LastName { get; set; } = string.Empty;
        
        public string? PhoneNumber { get; set; }
        
        [Required]
        public List<int> RoleIds { get; set; } = new List<int>();
        
        public bool IsActive { get; set; } = true;
        public bool EmailVerified { get; set; } = false;
    }
}
