namespace Suntravel.Endpoint.LanguageEndpoints.LanguageRequest
{
    public class UpdateLanguageRequest
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
