using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MessageSendConfiguration : IEntityTypeConfiguration<MessageSend>
    {
        public void Configure(EntityTypeBuilder<MessageSend> builder)
        {
            builder.HasOne(p => p.MessageGroup);
            builder.HasOne(p => p.MessageSendStatus);
            builder.HasMany(p => p.MessageSendDetails).WithOne(p => p.MessageSend).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(p => p.MappedColumns).WithOne(p => p.MessageSend).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
