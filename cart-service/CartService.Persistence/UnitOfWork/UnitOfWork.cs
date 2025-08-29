using CartService.Domain.Primitives;
using CartService.Domain.Repositories;
using CartService.Persistence.Outbox;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CartService.Persistence.UnitOfWork
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly CartServiceDbContext _dbContext;

        public UnitOfWork(CartServiceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertDomainEventsToOutbox();
            await _dbContext.SaveChangesAsync(cancellationToken);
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
                foreach (var integration in Outbox.DomainEventMapper.Map(de))
                {
                    var t = integration.GetType();
                    outbox.Add(new OutboxMessage
                    {
                        Id = Guid.NewGuid(),
                        OccurredOnUtc = DateTime.UtcNow,
                        Type = t.AssemblyQualifiedName!,
                        Content = JsonConvert.SerializeObject(integration, new JsonSerializerSettings
                        {
                            TypeNameHandling = TypeNameHandling.All
                        })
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
