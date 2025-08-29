using Asp.Versioning;
using MassTransit.Mediator;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Abstractions;
using PaymentService.Application.Commands.ConfirmPayment;
using PaymentService.Application.Queries.GetPaymentByOrderId;
using PaymentService.Domain.Contracts.Request;
using PaymentService.Domain.Contracts.Response;

namespace PaymentService.Controllers
{
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class PaymentsController : ApiController
    {
        public PaymentsController(ISender sender) : base(sender)
        {
        }

        [HttpGet("{orderId:guid}")]
        [ProducesResponseType(typeof(PaymentDto), 200)]
        public async Task<IActionResult> GetByOrder([FromRoute] Guid orderId, CancellationToken ct)
        {
            var response = await Sender.Send(new GetPaymentByOrderIdQuery(orderId), ct);

            return response.IsSuccess
                ? Ok(response.Value)
                : HandleFailure(response);
        }

        [HttpPost("confirm/{orderId:guid}")]
        public async Task<IActionResult> Confirm([FromRoute] Guid orderId, [FromBody] ConfirmPaymentRequest req, CancellationToken ct)
        {
            var response = await Sender.Send(new ConfirmPaymentCommand(orderId, req), ct);
            return response.IsSuccess ? NoContent() : HandleFailure(response);
        }
    }
}
