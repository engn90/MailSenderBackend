using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MessageSendDetailStatusConfiguration : IEntityTypeConfiguration<MessageSendDetailStatus>
    {
        public void Configure(EntityTypeBuilder<MessageSendDetailStatus> builder)
        {
            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.SystemName).IsRequired();
        }
    }
}
