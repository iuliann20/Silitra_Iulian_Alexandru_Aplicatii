using MediatR;
using NotificationService.Domain.Shared;

namespace NotificationService.Application.Abstractions.Messaging;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}
