using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Abstractions;
using OrderService.Application.Commands.CancelOrder;
using OrderService.Application.Commands.PlaceOrder;
using OrderService.Application.Queries.GetMyOrders;
using OrderService.Application.Queries.GetOrderById;
using OrderService.Domain.Contracts.Request;
using OrderService.Domain.Contracts.Response;
using OrderService.Infrastructure.Auth;

namespace OrderService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class OrdersController : ApiController
    {
        public OrdersController(ISender sender) : base(sender)
        {
        }

        [HttpPost("place")]
        [ProducesResponseType(typeof(object), 201)]
        public async Task<IActionResult> Place([FromBody] PlaceOrderRequest req, CancellationToken ct)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new PlaceOrderCommand(userId, req), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }

        [HttpGet("by-id/{id:guid}")]
        [ProducesResponseType(typeof(OrderDto), 200)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await Sender.Send(new GetOrderByIdQuery(User.GetUserId(), User.IsAdmin(), id), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);

        }

        [HttpGet("my-orders")]
        [ProducesResponseType(typeof(PagedResult<OrderDto>), 200)]
        public async Task<IActionResult> MyOrders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var userId = User.GetUserId();

            var response = await Sender.Send(new GetMyOrdersQuery(userId, pageNumber, pageSize), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);

        }

        [HttpPost("cancel/{id:guid}")]
        public async Task<IActionResult> Cancel([FromRoute] Guid id, [FromQuery] string reason = "user cancelled", CancellationToken ct = default)
        {
            var response = await Sender.Send(new CancelOrderCommand(User.GetUserId(), id, reason), ct);

            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }
    }
}
