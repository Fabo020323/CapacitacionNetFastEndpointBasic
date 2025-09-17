using Suntravel.Abstractions;
using Suntravel.Utils;

namespace Suntravel.Behaviors;

public class LoggingBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse> where TRequest : ICommand<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }
    public async Task<Result<TResponse>> HandleAsync(TRequest request, Func<Task<Result<TResponse>>> next, CancellationToken cancellationToken)
    {
        _logger.LogInformation("➡️ Handling {RequestType}: {@Request}", typeof(TRequest).Name, request);

        var response = await next();

        _logger.LogInformation("✅ Handled {RequestType}: {@Response}", typeof(TRequest).Name, response.Data);

        return response;
    }
}

