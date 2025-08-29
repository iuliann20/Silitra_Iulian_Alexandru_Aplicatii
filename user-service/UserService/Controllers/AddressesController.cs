using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserService.Abstractions;
using UserService.Application.Commands.Addresses.CreateAddress;
using UserService.Application.Commands.Addresses.DeleteAddress;
using UserService.Application.Commands.Addresses.SetDefaultAddress;
using UserService.Application.Commands.Addresses.UpdateAddress;
using UserService.Application.Queries.Addresses.GetAddresses;
using UserService.Contracts.Requests;
using UserService.Infrastructure.Auth;

namespace UserService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AddressesController : ApiController
    {
        public AddressesController(ISender sender) : base(sender)
        {
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<AddressResponse>), 200)]
        public async Task<IActionResult> GetMine(CancellationToken ct)
        {
            var userId = User.GetUserId();
            var response = await Sender.Send(new GetAddressesQuery(userId), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateAddressRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new CreateAddressCommand(userId, req.Street, req.City, req.ZipCode, req.Country, req.IsDefault), ct);

            return response.IsSuccess ? CreatedAtAction(nameof(GetMine), new { response.Value }, new { response.Value }) : HandleFailure(response);
        }

        [HttpPut("update/{addressId:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid addressId, [FromBody] UpdateAddressRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new UpdateAddressCommand(userId, addressId, req.Street, req.City, req.ZipCode, req.Country), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [HttpDelete("{addressId:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid addressId, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new DeleteAddressCommand(userId, addressId), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);

        }

        [HttpPost("set-default/{addressId:guid}")]
        public async Task<IActionResult> SetDefault([FromRoute] Guid addressId, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new SetDefaultAddressCommand(userId, addressId), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }
    }
}
