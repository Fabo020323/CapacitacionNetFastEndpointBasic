using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest
{
    public class DeleteUserRequest
    {
        [Required(ErrorMessage = "El ID del usuario es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del usuario debe ser mayor a 0")]
        public int UserId { get; set; }
    }
}
