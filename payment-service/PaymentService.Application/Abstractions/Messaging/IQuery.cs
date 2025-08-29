using MediatR;
using PaymentService.Domain.Shared;

namespace PaymentService.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}