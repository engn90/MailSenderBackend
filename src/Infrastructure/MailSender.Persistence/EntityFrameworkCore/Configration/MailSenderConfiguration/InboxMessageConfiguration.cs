using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
    {
        public void Configure(EntityTypeBuilder<InboxMessage> builder)
        {
            builder.Property(p => p.Guid).IsRequired();
            builder.Property(p => p.MessageType).IsRequired();
            builder.Property(p => p.DataType).IsRequired();
            builder.Property(p => p.Data).IsRequired();
            builder.Property(p => p.CreationDate).IsRequired();
        }
    }
}
