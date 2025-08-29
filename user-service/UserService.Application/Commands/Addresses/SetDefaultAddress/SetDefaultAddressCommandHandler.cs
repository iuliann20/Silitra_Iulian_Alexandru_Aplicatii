using MediatR;
using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Addresses.SetDefaultAddress
{
    public sealed class SetDefaultAddressCommandHandler : ICommandHandler<SetDefaultAddressCommand>
    {
        private readonly IAddressRepository _addresses;
        private readonly IUnitOfWork _uow;

        public SetDefaultAddressCommandHandler(IAddressRepository addresses, IUnitOfWork uow)
        {
            _addresses = addresses;
            _uow = uow;
        }

        public async Task<Result> Handle(SetDefaultAddressCommand request, CancellationToken cancellationToken)
        {
            var entity = await _addresses.GetByIdAsync(request.AddressId, cancellationToken)
                      ?? throw new InvalidOperationException("Address not found.");

            if (entity.UserId != request.UserId)
                throw new UnauthorizedAccessException();

            await _addresses.ClearDefaultAsync(request.UserId, cancellationToken);
            entity.IsDefault = true;

            await _uow.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
