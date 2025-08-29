using Microsoft.Extensions.DependencyInjection;
using UserService.Domain.Entities;
using UserService.IntegrationTests.Configure;
using UserService.Persistence;

namespace UserService.IntegrationTests.MockData
{
    internal static class TestMockData
    {
        public static async Task<int> InsertDataWithDbContext(CustomWebApplicationFactory factory)
        {
            using (var scope = factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<UserServiceDbContext>();

                var id = await dbContext.SaveChangesAsync();
                return id;
            }
        }
    }
}
