using System.Text.Json.Serialization;

namespace Suntravel.Data.Models
{
    public class RequestBase
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NameAndLastName => $"{Name} {LastName}".Trim();
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Observations { get; set; } = string.Empty;
        public DateTime DateOfJourney { get; set; }
        public int NumberOfPeople { get; set; } = 1;
        public int ServiceId { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Created;
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum RequestStatus
    {
        Created,
        Pending,
        Accepted,
        Failed,
        Cancelled,
        Completed,
        QuoteCompleted
    }
}