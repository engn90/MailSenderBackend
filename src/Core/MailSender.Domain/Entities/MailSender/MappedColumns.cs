using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MappedColumns : AuditableEntity
    {
        public int MessageSendId { get; set; }
        public int AttributeId { get; set; }
        public string ColumnName { get; set; }
        public Attribute? Attribute { get; set; }
        public MessageSend? MessageSend { get; set; }

    }
}
