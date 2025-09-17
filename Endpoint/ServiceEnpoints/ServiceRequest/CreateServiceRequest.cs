namespace Suntravel.Endpoint.ServiceEnpoints.ServiceRequest
{
   
        public class CreateServiceRequest
        {
            public IFormFile PrincipalImage { get; set; }
            public List<IFormFile>? Images { get; set; } = new List<IFormFile>();

            public string PrincipalName { get; set; } = string.Empty;
            public string Name { get; set; }
            public string Description { get; set; }
            public string LanguageCode = "es";
            public List<string>? IncludedServices { get; set; } = new List<string>();

        }



}
