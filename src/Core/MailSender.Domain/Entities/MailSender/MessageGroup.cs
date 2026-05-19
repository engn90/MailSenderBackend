using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageGroup : AuditableEntity
    {
        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public IList<MessageGroupTemplate>? MessageGroupTemplates { get; set; }
    }
}
