using Suntravel.Utils;

namespace Suntravel.Abstractions;

public interface IRequest<TResponse>
{
    
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
    
}