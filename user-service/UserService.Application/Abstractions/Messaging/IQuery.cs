using MediatR;
using UserService.Domain.Shared;

namespace UserService.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}