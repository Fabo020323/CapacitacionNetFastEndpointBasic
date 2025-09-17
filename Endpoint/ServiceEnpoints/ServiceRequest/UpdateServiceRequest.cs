namespace Suntravel.Endpoint.ServiceEnpoints.ServiceRequest
{
    public class UpdateServiceRequest
    {
        public int IdServicesUpdate { get; set; }
        public int? IdTranslateServiceUpdate { get; set; }
        public string PrincipalName { get; set; } = string.Empty;
        public string? LanguageCodeUpdateSearch { get; set; }
        public string? LanguageCodeUpdateUpdate { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
        public string? Description { get; set; }
        public List<string>? IncludedServices { get; set; } = new List<string>();
        public List<string>? Images { get; set; } = new List<string>();
        public List<IFormFile>? AdditionalImages { get; set; }

        public IFormFile? PrincipalImage { get; set; }

    }
}
