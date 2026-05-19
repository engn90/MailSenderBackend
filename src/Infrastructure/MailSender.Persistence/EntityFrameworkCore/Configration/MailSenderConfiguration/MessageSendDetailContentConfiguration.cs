using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MessageSendDetailContentConfiguration : IEntityTypeConfiguration<MessageSendDetailContent>
    {
        public void Configure(EntityTypeBuilder<MessageSendDetailContent> builder)
        {
            builder.HasOne(p => p.MessageSendDetail).WithOne(p => p.MessageSendDetailContent).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
