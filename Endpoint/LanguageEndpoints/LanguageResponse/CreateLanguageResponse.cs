namespace Suntravel.Endpoint.LanguageEndpoints.LanguageResponse
{
    public class CreateLanguageResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Message { get; set; } = "Language created successfully";
    }
}
