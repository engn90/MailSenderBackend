using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MessageGroupTemplateConfiguration : IEntityTypeConfiguration<MessageGroupTemplate>
    {
        public void Configure(EntityTypeBuilder<MessageGroupTemplate> builder)
        {
            builder.HasOne(p => p.MessageGroup).WithMany(p => p.MessageGroupTemplates).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Template);
        }
    }
}
