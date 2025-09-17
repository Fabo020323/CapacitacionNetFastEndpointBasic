using Suntravel.Data.Models;

namespace Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse
{
    public class GetRequestBaseByIdResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NameAndLastName => $"{Name} {LastName}".Trim();
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Observations { get; set; } = string.Empty;
        public DateTime DateOfJourney { get; set; }
        public int NumberOfPeople { get; set; }
        public int ServiceId { get; set; }
        public decimal Amount { get; set; }
        public RequestStatus Status { get; set; }
    }
}
