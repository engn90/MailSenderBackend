using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class AttributeConfiguration : IEntityTypeConfiguration<Domain.Entities.MailSender.Attribute>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.MailSender.Attribute> builder)
        {
            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.IsRequired).IsRequired();
            builder.Property(p => p.RowVersionatedOn).IsRowVersion();
        }
    }
}
