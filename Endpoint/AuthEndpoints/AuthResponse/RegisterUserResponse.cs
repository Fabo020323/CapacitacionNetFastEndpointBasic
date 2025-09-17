using Suntravel.Services.AuthServices.AuthResults;

namespace Suntravel.Endpoint.AuthEndpoints.AuthResponse
{
    public class RegisterUserResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserDto? User { get; set; }
        public string? Token { get; set; }
    }
}