using Suntravel.Abstractions;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Utils;

namespace Suntravel.Behaviors;

public class RequestPipeline
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RequestPipeline> _logger;

    public RequestPipeline(IServiceProvider serviceProvider, ILogger<RequestPipeline> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<Result<TResponse>> Execute<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken = default) where TRequest : ICommand<TResponse>
    {
        var handler = _serviceProvider
            .GetRequiredService<IRequestHandler<TRequest, TResponse>>();
        
        var behaviors = _serviceProvider
            .GetServices<IPipelineBehavior<TRequest, TResponse>>()
            .Reverse()
            .ToList();
        
        _logger.LogInformation("Encontrados {Count} behaviors para {RequestName}", 
            behaviors.Count, typeof(TRequest).Name);

        Func<Task<Result<TResponse>>> pipeline = () => handler.HandleAsync(request, cancellationToken);

        // Aplicar todos los behaviors en orden inverso
        foreach (var behavior in behaviors)
        {
            var currentNext = pipeline;
            pipeline = () => behavior.HandleAsync(request, currentNext, cancellationToken);
        }

        return await pipeline();
    }
}

