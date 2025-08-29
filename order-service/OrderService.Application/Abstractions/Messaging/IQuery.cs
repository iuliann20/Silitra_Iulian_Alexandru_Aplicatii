using MediatR;
using OrderService.Domain.Shared;

namespace OrderService.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}