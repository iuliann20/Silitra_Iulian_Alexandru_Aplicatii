using Microsoft.Extensions.DependencyInjection;
using OrderService.Domain.Entities;
using OrderService.IntegrationTests.Configure;
using OrderService.Persistence;

namespace OrderService.IntegrationTests.MockData
{
    internal static class TestMockData
    {
        public static async Task<int> InsertDataWithDbContext(CustomWebApplicationFactory factory)
        {
            using (var scope = factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<OrderServiceDbContext>();

                var id = await dbContext.SaveChangesAsync();
                return id;
            }
        }
    }
}
