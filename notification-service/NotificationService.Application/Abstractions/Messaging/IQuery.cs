using MediatR;
using NotificationService.Domain.Shared;

namespace NotificationService.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}