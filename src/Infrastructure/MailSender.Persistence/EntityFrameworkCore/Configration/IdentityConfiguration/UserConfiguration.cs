using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(a => a.TenantId).IsRequired();
            builder.Property(x => x.Email).IsRequired();
            builder.Property(x => x.FirstName).IsRequired();
            builder.Property(x => x.LastName).IsRequired();
            builder.Property(x => x.PasswordHash).IsRequired();
            builder.Property(x => x.IsExternalUser).IsRequired();
            builder.Property(x => x.RowVersionatedOn).IsRowVersion();
            builder.HasMany(x => x.PasswordHistories).WithOne(x => x.User);
            builder.HasOne(x => x.UserStatusType);
            builder.HasMany(x => x.UserApplications).WithOne(x => x.User);
            builder.HasMany(x => x.UserCompanies).WithOne(x => x.User);
        }
    }
}
