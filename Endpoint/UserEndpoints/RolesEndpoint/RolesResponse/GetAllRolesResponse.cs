namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse
{
    public class GetAllRolesResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int UsersCount { get; set; }
        public int PermissionsCount { get; set; }
    }
}
