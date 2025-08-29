using Microsoft.EntityFrameworkCore;
using NotificationService.Persistence;

namespace NotificationService.Helpers
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using NotificationServiceDbContext dbContext = scope.ServiceProvider.GetService<NotificationServiceDbContext>();
            dbContext.Database.Migrate();
        }
    }
}
