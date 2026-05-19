using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<OutboxMessage> builder)
        {
            builder.Property(p => p.Guid).IsRequired();
            builder.Property(p => p.MessageType).IsRequired();
            builder.Property(p => p.DataType).IsRequired();
            builder.Property(p => p.Data).IsRequired();
            builder.Property(p => p.OccurredOn).IsRequired();
            builder.Property(p => p.RetryCount).IsRequired();
            builder.Property(p => p.MessageState).IsRequired();
            builder.Property(p => p.ProcessedDate).IsRequired(false);
        }
    }
}
