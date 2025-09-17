using System.Text.Json.Serialization;

namespace Suntravel.Data.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BlogType
    {
        Destinations,
        Beaches ,
        Gastronomy ,
        TravelTips ,
        Stories ,
        Culture

    }
}