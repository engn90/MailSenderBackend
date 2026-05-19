using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.HasOne(x => x.Role).WithMany(x => x.UserRoles);
            builder.HasOne(x => x.UserApplication).WithMany(x => x.UserRoles);
        }
    }
}
