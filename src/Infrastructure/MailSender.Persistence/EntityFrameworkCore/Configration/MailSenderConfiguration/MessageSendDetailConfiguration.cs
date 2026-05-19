using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MessageSendDetailConfiguration : IEntityTypeConfiguration<MessageSendDetail>
    {
        public void Configure(EntityTypeBuilder<MessageSendDetail> builder)
        {
            builder.HasOne(p => p.MessageSend).WithMany(p => p.MessageSendDetails).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.MessageSendDetailContent).WithOne(p => p.MessageSendDetail).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.MessageSendDetailStatus);
        }
    }
}

