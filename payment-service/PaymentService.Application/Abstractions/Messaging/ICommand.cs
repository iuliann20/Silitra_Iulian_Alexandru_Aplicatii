using MediatR;
using PaymentService.Domain.Shared;

namespace PaymentService.Application.Abstractions.Messaging;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}
