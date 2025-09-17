namespace Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;

public record UpdateRequestStatusResponse
(
    string? ErrorMessage,
    bool Success
){}