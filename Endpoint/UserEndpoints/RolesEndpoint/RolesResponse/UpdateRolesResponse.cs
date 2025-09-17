namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse
{
    public class UpdateRolesResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } 
        public bool IsActive { get; set; } 

    }
}