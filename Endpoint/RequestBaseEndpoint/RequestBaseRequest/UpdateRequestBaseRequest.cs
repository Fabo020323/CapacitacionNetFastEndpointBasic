namespace Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest
{
    public class UpdateRequestBaseRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Observations { get; set; } = string.Empty;
        public DateTime DateOfJourney { get; set; }
        public int NumberOfPeople { get; set; } = 1;
    }
}
