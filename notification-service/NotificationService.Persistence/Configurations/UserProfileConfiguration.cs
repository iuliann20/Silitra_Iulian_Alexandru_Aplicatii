using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Domain.Entities;
using NotificationService.Persistence.Constants;

namespace NotificationService.Persistence.Configurations
{
    internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> b)
        {
            b.ToTable(TableNames.UserProfiles);
            b.HasKey(x => x.Id);

            b.HasIndex(x => x.UserId).IsUnique();
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
            b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            b.Property(x => x.IsActive).IsRequired();
            b.Property(x => x.LastUpdatedUtc).IsRequired();
        }
    }
}
