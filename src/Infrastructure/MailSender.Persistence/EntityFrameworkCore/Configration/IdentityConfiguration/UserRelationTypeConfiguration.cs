using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserRelationTypeConfiguration : IEntityTypeConfiguration<UserRelationType>
    {
        public void Configure(EntityTypeBuilder<UserRelationType> builder)
        {
            builder.Property(p => p.Name).IsRequired();
        }
    }
}
