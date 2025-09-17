using Suntravel.Data.Models;

namespace Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;

public record UpdateRequestStatusRequest(
    RequestStatus Status,
    int RequestId)
{}