namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse
{
    public class GetByIdRoleResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int UsersCount { get; set; }
        public List<PermissionDto> Permissions { get; set; } = new();
    }

    public class PermissionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Resource { get; set; }
        public DateTime AssignedAt { get; set; }
    }
}
