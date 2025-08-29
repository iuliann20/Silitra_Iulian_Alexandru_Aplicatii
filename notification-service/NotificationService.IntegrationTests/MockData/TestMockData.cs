using Microsoft.Extensions.DependencyInjection;
using NotificationService.IntegrationTests.Configure;
using NotificationService.Persistence;

namespace NotificationService.IntegrationTests.MockData
{
    internal static class TestMockData
    {
        public static async Task<int> InsertDataWithDbContext(CustomWebApplicationFactory factory)
        {
            using (var scope = factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<NotificationServiceDbContext>();

                var id = await dbContext.SaveChangesAsync();
                return id;
            }
        }
    }
}
