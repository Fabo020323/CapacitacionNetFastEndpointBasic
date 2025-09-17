using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest
{
    public class CreateRolesRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
    }
}