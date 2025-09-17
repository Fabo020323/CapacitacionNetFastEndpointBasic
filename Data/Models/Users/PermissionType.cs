using System.Text.Json.Serialization;
namespace Suntravel.Data.Models.Users
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PermissionType : short
    {
        ViewAll = 1,
        ViewDetails = 2,
        Create = 3,
        Edit = 4,
        Delete = 5,
        Process = 6,      // Para pagos
        Export = 7,       // Para exportar datos
        Import = 8,       // Para importar datos
        Other = 99
    }
}