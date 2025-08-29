using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Persistence.Constants;

namespace NotificationService.Persistence.Configurations
{
    internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<Outbox.OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<Outbox.OutboxMessage> b)
        {
            b.ToTable(TableNames.OutboxMessages);
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).IsRequired().HasMaxLength(500);
            b.Property(x => x.Content).IsRequired();
            b.Property(x => x.OccurredOnUtc).IsRequired();
        }
    }
}
