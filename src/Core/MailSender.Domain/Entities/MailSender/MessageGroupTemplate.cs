using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageGroupTemplate : AuditableEntity
    {
        public int MessageGroupId { get; set; }
        public int TemplateId { get; set; }
        public MessageGroup? MessageGroup { get; set; }
        public Template? Template { get; set; }
    }
}
