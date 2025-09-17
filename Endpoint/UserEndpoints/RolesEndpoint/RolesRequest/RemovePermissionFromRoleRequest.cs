using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest
{
    public class RemovePermissionFromRoleRequest
    {
        [Required(ErrorMessage = "El ID del rol es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del rol debe ser mayor a 0")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "El ID del permiso es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del permiso debe ser mayor a 0")]
        public int PermissionId { get; set; }
    }
}
