using Asp.Versioning;
using CartService.Abstractions;
using CartService.Application.Commands.AddItem;
using CartService.Application.Commands.ClearCart;
using CartService.Application.Commands.RemoveItem;
using CartService.Application.Commands.SetQuantity;
using CartService.Application.Queries.GetCart;
using CartService.Domain.Contracts.Request;
using CartService.Domain.Contracts.Response;
using CartService.Infrastructure.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class CartController : ApiController
    {
        public CartController(ISender sender) : base(sender)
        {
        }

        [HttpGet("get")]
        [ProducesResponseType(typeof(CartDto), 200)]
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new GetCartQuery(userId), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddItemRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new AddItemCommand(userId, req.ProductId, req.Quantity), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }

        [HttpPut("items/{productId:guid}")]
        public async Task<IActionResult> SetQuantity([FromRoute] Guid productId, [FromBody] SetQuantityRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new SetQuantityCommand(userId, productId, req.Quantity), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);

        }

        [HttpDelete("items/{productId:guid}")]
        public async Task<IActionResult> Remove([FromRoute] Guid productId, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new RemoveItemCommand(userId, productId), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);

        }

        [HttpPost("clear")]
        public async Task<IActionResult> Clear(CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new ClearCartCommand(userId), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }
    }
}
