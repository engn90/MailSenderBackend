using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserStatusTypeConfiguration : IEntityTypeConfiguration<UserStatusType>
    {
        public void Configure(EntityTypeBuilder<UserStatusType> builder)
        {
            builder.Property(p => p.Name).IsRequired();
        }
    }
}
