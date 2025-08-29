using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using NotificationService.Domain.Primitives;
using NotificationService.Domain.Repositories;
using NotificationService.Persistence.Outbox;

namespace NotificationService.Persistence.UnitOfWork
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly NotificationServiceDbContext _dbContext;

        public UnitOfWork(NotificationServiceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertDomainEventsToOutbox();
            UpdateAuditableEntities();

            return _dbContext.SaveChangesAsync(cancellationToken);
        }

        private void ConvertDomainEventsToOutbox()
        {
            var domainEvents = _dbContext.ChangeTracker
                .Entries<AggregateRoot>()
                .Select(x => x.Entity)
                .SelectMany(ar =>
                {
                    var evs = ar.GetDomainEvents().ToList();
                    ar.ClearDomainEvents();
                    return evs;
                })
                .ToList();

            if (!domainEvents.Any()) return;

            var outbox = new List<OutboxMessage>();
            foreach (var de in domainEvents)
            {
                foreach (var ie in DomainEventMapper.Map(de))
                {
                    outbox.Add(new OutboxMessage
                    {
                        Id = Guid.NewGuid(),
                        OccurredOnUtc = DateTime.UtcNow,
                        Type = ie.GetType().AssemblyQualifiedName!,
                        Content = JsonConvert.SerializeObject(ie, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All })
                    });
                }
            }

            _dbContext.Set<OutboxMessage>().AddRange(outbox);
        }

        private void UpdateAuditableEntities()
        {
            IEnumerable<EntityEntry<IAuditableEntity>> entries =
                _dbContext
                    .ChangeTracker
                    .Entries<IAuditableEntity>();

            foreach (EntityEntry<IAuditableEntity> entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    entityEntry.Property(a => a.CreatedOnUtc)
                        .CurrentValue = DateTime.UtcNow;
                }

                if (entityEntry.State == EntityState.Modified)
                {
                    entityEntry.Property(a => a.ModifiedOnUtc)
                        .CurrentValue = DateTime.UtcNow;
                }
            }
        }
    }
}
