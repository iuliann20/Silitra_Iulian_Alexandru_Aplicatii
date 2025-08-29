using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Addresses.DeleteAddress
{
    public sealed class DeleteAddressCommandHandler : ICommandHandler<DeleteAddressCommand>
    {
        private readonly IAddressRepository _addresses;
        private readonly IUnitOfWork _uow;

        public DeleteAddressCommandHandler(IAddressRepository addresses, IUnitOfWork uow)
        {
            _addresses = addresses; _uow = uow;
        }

        public async Task<Result> Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
        {
            var entity = await _addresses.GetByIdAsync(request.AddressId, cancellationToken)
                    ?? throw new InvalidOperationException("Address not found.");

            if (entity.UserId != request.UserId)
                throw new UnauthorizedAccessException();

            _addresses.Remove(entity);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
