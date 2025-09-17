namespace Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest
{
    public class CreateRequestBaseRequest
    {
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Observations { get; set; } = string.Empty;
        public int NumberOfPeople { get; set; } = 1;
        public int ServiceId { get; set; }
    }
}
