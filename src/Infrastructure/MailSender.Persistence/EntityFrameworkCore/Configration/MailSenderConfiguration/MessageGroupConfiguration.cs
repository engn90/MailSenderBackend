using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MessageGroupConfiguration : IEntityTypeConfiguration<MessageGroup>
    {
        public void Configure(EntityTypeBuilder<MessageGroup> builder)
        {
            builder.HasMany(p => p.MessageGroupTemplates).WithOne(p => p.MessageGroup).OnDelete(DeleteBehavior.Cascade);
            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.IsDefault).IsRequired();
        }
    }
}
