namespace Suntravel.Endpoint.ServiceEnpoints.ServiceResponse
{
    public class GetByIdServiceResponse
    {
        public int IdService { get; set; }
        public string PrincipalImage { get; set; }
        public string PrincipalName { get; set; } = string.Empty;
        public List<string>? Images { get; set; }
        public bool IsActive { get; set; }
        public List<string>? IncludedServices { get; set; } = new List<string>();

        public List<GetByIdServiceTranslateResponse> ServiceTranslates { get; set; } = new ();


    }

    public class GetByIdServiceTranslateResponse
    {
        public int Id { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string>? IncludedServices { get; set; } = new List<string>();
    }
}
