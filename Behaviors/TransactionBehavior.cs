using Microsoft.EntityFrameworkCore;
using Suntravel.Abstractions;
using Suntravel.Data;
using Suntravel.Utils;
using Suntravel.Utils.Extensions;

namespace Suntravel.Behaviors;

public class TransactionBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse> 
    where TRequest : ICommand<TResponse>
{
    private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger;
    private readonly SuntravelDbContext _dbContext;
    // private readonly IOrderingIntegrationEventService _orderingIntegrationEventService;

    public TransactionBehavior(SuntravelDbContext dbContext,
        ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentException(nameof(SuntravelDbContext));
        _logger = logger ?? throw new ArgumentException(nameof(ILogger));
    }

    public async Task<Result<TResponse>> HandleAsync(TRequest request, Func<Task<Result<TResponse>>> next, CancellationToken cancellationToken)
    {
        var response = default(Result<TResponse>);
        var typeName = request.GetGenericTypeName();

        try
        {
            if (_dbContext.HasActiveTransaction)
            {
                return await next();
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.BeginTransactionAsync();
                
                _logger.LogInformation("Begin transaction {TransactionId} for {RequestName} ({@Request})", transaction.TransactionId, typeName, request);
                
                response = await next();
                
                await _dbContext.CommitTransactionAsync(transaction);
                
                _logger.LogInformation("Commit transaction {TransactionId} for {RequestName}", transaction.TransactionId, typeName); 
            });

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error Handling transaction for {RequestName} ({@Request})", typeName, request);

            throw;
        }
    }
}