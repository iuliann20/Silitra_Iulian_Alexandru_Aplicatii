using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Addresses.CreateAddress
{
    public sealed class CreateAddressCommandHandler : ICommandHandler<CreateAddressCommand, Guid>
    {
        private readonly IAddressRepository _addresses;
        private readonly IUnitOfWork _uow;

        public CreateAddressCommandHandler(IAddressRepository addresses, IUnitOfWork uow)
        {
            _addresses = addresses;
            _uow = uow;
        }
        public async Task<Result<Guid>> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
        {
            if (request.IsDefault)
            {
                await _addresses.ClearDefaultAsync(request.UserId, cancellationToken);
            }

            var entity = new Address
            {
                UserId = request.UserId,
                Street = request.Street,
                City = request.City,
                ZipCode = request.ZipCode,
                Country = request.Country,
                IsDefault = request.IsDefault
            };

            await _addresses.AddAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success(entity.Id);
        }
    }
}
