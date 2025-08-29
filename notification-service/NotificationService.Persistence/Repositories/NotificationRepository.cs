using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;

namespace NotificationService.Persistence.Repositories
{
    public sealed class NotificationRepository : INotificationRepository
    {
        private readonly NotificationServiceDbContext _db;
        public NotificationRepository(NotificationServiceDbContext db) => _db = db;

        public async Task AddAsync(Notification n, CancellationToken ct = default) =>
            await _db.Set<Notification>().AddAsync(n, ct);

        public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            _db.Set<Notification>().FirstOrDefaultAsync(n => n.Id == id, ct);

        public IQueryable<Notification> Query() => _db.Set<Notification>().AsQueryable();
    }
}
