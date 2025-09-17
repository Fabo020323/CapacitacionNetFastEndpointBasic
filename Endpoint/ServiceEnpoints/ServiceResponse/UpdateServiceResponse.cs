namespace Suntravel.Endpoint.ServiceEnpoints.ServiceResponse
{
    public class UpdateServiceResponse
    {
        public int TranslateId { get; set; }
        public int ServiceId { get; set; }
        public string PrincipalName { get; set; } 
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? PrincipalImage { get; set; }
        public List<string>? Images { get; set; } = new List<string>();
        public bool IsActive { get; set; } 
        public List<string>? IncludedServices { get; set; } = new List<string>(); 


    }
}
