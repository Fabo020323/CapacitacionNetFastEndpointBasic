
namespace Suntravel.Endpoint.ServiceEnpoints.ServiceResponse
{
    public class CreateServiceResponse
    {
        public int ServiceId { get; set; }
        public string PrincipalName { get; set; } = string.Empty;
        public List<string> Images { get; set; }
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? PrincipalImage { get; set; }
        public int IdTranslate { get; set; } = 0;
        public List<string>? IncludedServices { get; set; } = new List<string>();
    }
}
