using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserApplicationConfiguration : IEntityTypeConfiguration<UserApplication>
    {
        public void Configure(EntityTypeBuilder<UserApplication> builder)
        {
            builder.Property(x => x.TenantApplicationId).IsRequired();
            builder.Property(x => x.PreferredLanguage).IsRequired();
            builder.HasOne(x => x.User).WithMany(x => x.UserApplications);
            builder.HasMany(x => x.UserRoles).WithOne(x => x.UserApplication);
        }
    }
}
