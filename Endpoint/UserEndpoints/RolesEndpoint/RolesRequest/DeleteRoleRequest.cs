using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest
{
    public class DeleteRoleRequest
    {
        [Required(ErrorMessage = "El ID del rol es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del rol debe ser mayor a 0")]
        public int RoleId { get; set; }
    }
}
