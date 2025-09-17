namespace Suntravel.Data.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public List<string>? Images { get; set; } = new List<string>();
        public ICollection<BlogServices>? BlogServices { get; set; } = new List<BlogServices>();
        public ICollection<ServiceTranslate>? ServiceTranslates { get; set; } = new List<ServiceTranslate>();   
        public bool IsActive { get; set; } = true;
        public List<string>? IncludedServices { get; set; } = new List<string>();
    }

    public class ServiceTranslate
    {
        public int Id { get; set; }
        public int IdService { get; set; }
        public Language Language { get; set; } = new Language();
        public int LanguageId { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Service Service { get; set; } = null!;
        public List<string>? IncludedServices { get; set; } = new List<string>();
    }
}
