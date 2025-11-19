using TFC.Domain.Abstractions;
using MediatR;

namespace TFC.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
    
}