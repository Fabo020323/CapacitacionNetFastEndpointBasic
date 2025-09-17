namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionResponse
{
    public class GetAllPermissionsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Resource { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int RolesCount { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }
}
