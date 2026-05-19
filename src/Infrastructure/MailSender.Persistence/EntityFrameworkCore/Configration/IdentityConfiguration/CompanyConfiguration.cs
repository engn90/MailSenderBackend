using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.TenantId).IsRequired();
            builder.HasMany(p => p.UserCompanies).WithOne(x => x.Company);
        }
    }
}
