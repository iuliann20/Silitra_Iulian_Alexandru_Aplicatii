using Microsoft.Extensions.DependencyInjection;
using PaymentService.Domain.Entities;
using PaymentService.IntegrationTests.Configure;
using PaymentService.Persistence;

namespace PaymentService.IntegrationTests.MockData
{
    internal static class TestMockData
    {
        public static async Task<int> InsertDataWithDbContext(CustomWebApplicationFactory factory)
        {
            using (var scope = factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<PaymentServiceDbContext>();

                var id = await dbContext.SaveChangesAsync();
                return id;
            }
        }
    }
}
