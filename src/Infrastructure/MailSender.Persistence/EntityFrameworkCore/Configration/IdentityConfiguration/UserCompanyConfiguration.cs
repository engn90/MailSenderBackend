using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserCompanyConfiguration : IEntityTypeConfiguration<UserCompany>
    {
        public void Configure(EntityTypeBuilder<UserCompany> builder)
        {
            builder.HasKey(x => new { x.UserId, x.CompanyId });
            builder.HasOne(x => x.Company).WithMany(x => x.UserCompanies);
        }
    }
}
