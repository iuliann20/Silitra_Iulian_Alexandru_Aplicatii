using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Abstractions;
using OrderService.Application.Queries.SearchOrders;
using OrderService.Domain.Contracts.Request;
using OrderService.Domain.Contracts.Response;

namespace OrderService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : ApiController
    {
        public AdminOrdersController(ISender sender) : base(sender)
        {
        }

        [HttpPost("search")]
        [ProducesResponseType(typeof(PagedResult<OrderDto>), 200)]
        public async Task<IActionResult> Search([FromBody] SearchOrdersRequest req, CancellationToken ct)
        {
            var response = await Sender.Send(new SearchOrdersQuery(req), ct);

            return response.IsSuccess ? Ok(response.Value) : HandleFailure(response);
        }
    }
}
