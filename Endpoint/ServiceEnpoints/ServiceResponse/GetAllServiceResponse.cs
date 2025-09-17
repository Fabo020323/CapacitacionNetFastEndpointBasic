using Suntravel.Data.Models;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;

namespace Suntravel.Endpoint.ServiceEnpoints.ServiceResponse
{
    public class GetAllServiceResponse
    {
            public int Id { get; set; }
            public string? PrincipalImage { get; set; }
            public string PrincipalName { get; set; } = string.Empty;
            public List<string>? Images { get; set; } = new();
            public List<BlogResponse>? BlogServices { get; set; } = new();
            public List<ServiceTranslateResponse>? ServiceTranslates { get; set; } = new();
            public bool IsActive { get; set; }
            public List<string>? IncludedServices { get; set; } = new List<string>();
    }
    public class ServiceTranslateResponse
    {
        public int IdTranslate { get; set; }
        public int IdService { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string>? IncludedServices { get; set; } = new List<string>();
    }
}
