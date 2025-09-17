namespace Suntravel.Endpoint.LanguageEndpoints.LanguageResponse
{
    public class GetLanguageByIdResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
