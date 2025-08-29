using Microsoft.EntityFrameworkCore;
using UserService.Persistence;

namespace UserService.Helpers
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using UserServiceDbContext dbContext = scope.ServiceProvider.GetService<UserServiceDbContext>();
            if (dbContext != null)
            {
                dbContext.Database.Migrate();
            }
        }
    }
}
