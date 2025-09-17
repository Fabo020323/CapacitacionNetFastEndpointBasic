namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse
{
    public class AsignPermissionToRoleResponse
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public DateTime AssignedAt { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
