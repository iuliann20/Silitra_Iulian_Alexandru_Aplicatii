using CartService.IntegrationTests.Configure;
using CartService.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace CartService.IntegrationTests.MockData
{
    internal static class TestMockData
    {
        public static async Task<int> InsertDataWithDbContext(CustomWebApplicationFactory factory)
        {
            using (var scope = factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CartServiceDbContext>();

                var id = await dbContext.SaveChangesAsync();
                return id;
            }
        }
    }
}
