using MediatR;
using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Addresses.UpdateAddress
{
    public sealed class UpdateAddressCommandHandler : ICommandHandler<UpdateAddressCommand>
    {
        private readonly IAddressRepository _addresses;
        private readonly IUnitOfWork _uow;

        public UpdateAddressCommandHandler(IAddressRepository addresses, IUnitOfWork uow)
        {
            _addresses = addresses;
            _uow = uow;
        }

        public async Task<Result> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
        {
            var entity = await _addresses.GetByIdAsync(request.AddressId, cancellationToken)
                     ?? throw new InvalidOperationException("Address not found.");

            if (entity.UserId != request.UserId)
                throw new UnauthorizedAccessException();

            entity.Street = request.Street;
            entity.City = request.City;
            entity.ZipCode = request.ZipCode;
            entity.Country = request.Country;

            await _uow.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
