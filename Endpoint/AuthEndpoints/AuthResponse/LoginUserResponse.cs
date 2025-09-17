using Suntravel.Services.AuthServices.AuthResults;

namespace Suntravel.Endpoint.AuthEndpoints.AuthResponse
{
    public class LoginUserResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public UserDto? User { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}