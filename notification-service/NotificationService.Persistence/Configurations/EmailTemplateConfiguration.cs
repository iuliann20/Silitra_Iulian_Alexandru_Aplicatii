using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Domain.Entities;
using NotificationService.Persistence.Constants;

namespace NotificationService.Persistence.Configurations
{
    internal sealed class EmailTemplateConfiguration : IEntityTypeConfiguration<EmailTemplate>
    {
        public void Configure(EntityTypeBuilder<EmailTemplate> b)
        {
            b.ToTable(TableNames.EmailTemplates);
            b.HasKey(x => x.Id);

            b.HasIndex(x => x.Key).IsUnique();
            b.Property(x => x.Key).IsRequired().HasMaxLength(150);
            b.Property(x => x.SubjectTemplate).IsRequired();
            b.Property(x => x.BodyTemplate).IsRequired();
            b.Property(x => x.IsHtml).IsRequired();
            b.Property(x => x.Description).HasMaxLength(400);
            b.Property(x => x.UpdatedAtUtc).IsRequired();
        }
    }
}
