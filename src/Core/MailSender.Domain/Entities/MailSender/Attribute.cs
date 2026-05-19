using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class Attribute : AuditableEntity
    {
        public string Name { get; set; }
        public bool IsRequired { get; set; }
        public byte[] RowVersionatedOn { get; set; }
    }
}
