using Asp.Versioning;
using CartService.Abstractions;
using CartService.Application.Commands.AddGuestItem;
using CartService.Application.Commands.MergeCart;
using CartService.Application.Commands.RemoveGuestItem;
using CartService.Application.Commands.SetGuestQuantity;
using CartService.Application.Queries.GetGuestCart;
using CartService.Domain.Contracts.Request;
using CartService.Domain.Contracts.Response;
using CartService.Infrastructure.Auth;
using MassTransit.Mediator;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    [AllowAnonymous]
    public class GuestCartController : ApiController
    {
        public GuestCartController(ISender sender) : base(sender)
        {
        }

        [HttpGet("by-guest-key/{guestKey}")]
        [ProducesResponseType(typeof(CartDto), 200)]
        public async Task<IActionResult> Get([FromRoute] string guestKey, CancellationToken ct)
        {
            var response = await Sender.Send(new GetGuestCartQuery(guestKey), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }

        [HttpPost("items")]
        public async Task<IActionResult> Add([FromBody] GuestAddItemRequest req, CancellationToken ct)
        {
            var response = await Sender.Send(new AddGuestItemCommand(req.GuestKey, req.ProductId, req.Quantity), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [HttpPut("items/{guestKey}/{productId:guid}")]
        public async Task<IActionResult> SetQuantity([FromRoute] string guestKey, [FromRoute] Guid productId, [FromBody] GuestSetQuantityRequest req, CancellationToken ct)
        {
            if (!string.Equals(req.GuestKey, guestKey, StringComparison.Ordinal))
                return BadRequest(new { error = "guestKey mismatch" });

            var response = await Sender.Send(new SetGuestQuantityCommand(guestKey, productId, req.Quantity), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);

        }

        [HttpDelete("items/{guestKey}/{productId:guid}")]
        public async Task<IActionResult> Remove([FromRoute] string guestKey, [FromRoute] Guid productId, CancellationToken ct)
        {
            var response = await Sender.Send(new RemoveGuestItemCommand(guestKey, productId), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);

        }

        [HttpPost("merge")]
        public async Task<IActionResult> Merge([FromBody] MergeCartRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();
            var response = await Sender.Send(new MergeCartCommand(userId, req.GuestKey), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);

        }
    }
}
