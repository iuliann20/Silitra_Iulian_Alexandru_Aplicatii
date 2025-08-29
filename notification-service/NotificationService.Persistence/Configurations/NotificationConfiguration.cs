using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Persistence.Constants;

namespace NotificationService.Persistence.Configurations
{
    internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> b)
        {
            b.ToTable(TableNames.Notifications);
            b.HasKey(x => x.Id);

            b.Property(x => x.ToEmail).IsRequired().HasMaxLength(200);
            b.Property(x => x.TemplateKey).IsRequired().HasMaxLength(150);
            b.Property(x => x.ModelJson).IsRequired();
            b.Property(x => x.SubjectRendered);
            b.Property(x => x.BodyRendered);
            b.Property(x => x.IsHtml).IsRequired();
            b.Property(x => x.Status).IsRequired().HasConversion<int>();
            b.Property(x => x.Attempts).IsRequired();
            b.Property(x => x.LastError).HasMaxLength(1000);
            b.Property(x => x.CorrelationId).HasMaxLength(100);
            b.Property(x => x.CreatedAtUtc).IsRequired();
            b.Property(x => x.UpdatedAtUtc).IsRequired();
            b.Property(x => x.SentAtUtc);
        }
    }
}
