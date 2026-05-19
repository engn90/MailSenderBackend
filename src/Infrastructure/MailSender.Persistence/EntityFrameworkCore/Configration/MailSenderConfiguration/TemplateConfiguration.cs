using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class TemplateConfiguration : IEntityTypeConfiguration<Template>
    {
        public void Configure(EntityTypeBuilder<Template> builder)
        {
            builder.HasOne(p => p.TemplateType);
            builder.HasMany(p => p.TemplateAttributes).WithOne(p => p.Template).OnDelete(DeleteBehavior.Cascade);
            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.Content).IsRequired();
        }
    }
}
