using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserService.Domain.Entities;
using UserService.Domain.Services;
using UserService.Persistence;

namespace UserService.Infrastructure.Startup
{
    public sealed class AdminDataSeederHostedService : IHostedService
    {
        private readonly IServiceProvider _sp;
        private readonly IConfiguration _cfg;
        private readonly ILogger<AdminDataSeederHostedService> _logger;

        public AdminDataSeederHostedService(IServiceProvider sp, IConfiguration cfg, ILogger<AdminDataSeederHostedService> logger)
        {
            _sp = sp; _cfg = cfg; _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<UserServiceDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            await db.Database.MigrateAsync(cancellationToken);

            var adminEmail = _cfg["AdminSeed:Email"];
            var adminPassword = _cfg["AdminSeed:Password"];
            var first = _cfg["AdminSeed:FirstName"] ?? "System";
            var last = _cfg["AdminSeed:LastName"] ?? "Administrator";

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            {
                _logger.LogWarning("Admin seeding skipped: missing AdminSeed config.");
                return;
            }

            var admin = await db.Set<User>().FirstOrDefaultAsync(u => u.Email == adminEmail, cancellationToken);
            if (admin is null)
            {
                admin = new User
                {
                    Email = adminEmail,
                    PasswordHash = hasher.Hash(adminPassword),
                    FirstName = first,
                    LastName = last,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await db.Set<User>().AddAsync(admin, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Seeded Admin user: {Email}", adminEmail);
            }

            var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111"); 
            var hasAdminRole = await db.Set<UserRole>()
                .AnyAsync(ur => ur.UserId == admin.Id && ur.RoleId == adminRoleId, cancellationToken);

            if (!hasAdminRole)
            {
                await db.Set<UserRole>().AddAsync(new UserRole
                {
                    UserId = admin.Id,
                    RoleId = adminRoleId
                }, cancellationToken);

                await db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Assigned Admin role to {Email}", adminEmail);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
