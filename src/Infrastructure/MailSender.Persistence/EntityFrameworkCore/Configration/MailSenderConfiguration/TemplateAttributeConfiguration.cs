using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class TemplateAttributeConfiguration : IEntityTypeConfiguration<TemplateAttribute>
    {
        public void Configure(EntityTypeBuilder<TemplateAttribute> builder)
        {
            builder.HasOne(p => p.Template).WithMany(p => p.TemplateAttributes).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Attribute);
        }
    }
}
