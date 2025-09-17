namespace Suntravel.Endpoint.LanguageEndpoints.LanguageRequest
{
    public class CreateLanguageRequest
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
