using Suntravel.Abstractions;
using Suntravel.Utils;

namespace Suntravel.Behaviors;

public interface IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    Task<Result<TResponse>> HandleAsync(
        TRequest request, 
        Func<Task<Result<TResponse>>> next, 
        CancellationToken cancellationToken);
}
