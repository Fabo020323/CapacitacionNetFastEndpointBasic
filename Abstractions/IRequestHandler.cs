using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Utils;

namespace Suntravel.Abstractions;

public interface IRequestHandler<TRequest,TResponse> where TRequest : ICommand<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TRequest request, CancellationToken cancellationToken = default);
}