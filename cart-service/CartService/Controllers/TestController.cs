using CartService.Domain.Events.Product;
using CartService.Infrastructure.Messaging.RabbitMQ;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Controllers
{
    [Route("api/test")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IRabbitMqPublisher _publisher;

        public TestController(IRabbitMqPublisher publisher)
        {
            _publisher = publisher;
        }

        [HttpPost("publish-product-created")]
        public async Task<IActionResult> PublishProductCreated()
        {
            var testEvent = new ProductCreatedIntegrationEvent(
                ProductId: Guid.NewGuid(),
                Name: "Test Product",
                CategoryId: Guid.NewGuid(),
                Price: 99.99m,
                StockQuantity: 100,
                IsActive: true,
                OccurredAtUtc: DateTime.UtcNow
            );

            await _publisher.PublishAsync(testEvent, "product-service-exchange", "product.created");

            return Ok(new { Message = "Product created event published", Event = testEvent });
        }
    }
}
