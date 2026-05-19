using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration
{
    public class MappedColumnsConfiguration : IEntityTypeConfiguration<MappedColumns>
    {
        public void Configure(EntityTypeBuilder<MappedColumns> builder)
        {
            builder.HasOne(p => p.MessageSend).WithMany(p => p.MappedColumns).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Attribute);

            builder.Property(p => p.ColumnName).IsRequired();
        }
    }
}
