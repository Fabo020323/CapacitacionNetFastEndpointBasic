using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest
{
    public class UpdateProfileRequest
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}


