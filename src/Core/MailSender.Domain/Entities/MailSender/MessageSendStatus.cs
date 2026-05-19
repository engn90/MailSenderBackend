using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageSendStatus : BaseEntity
    {
        public string Name { get; set; }
        public string SystemName { get; set; }
    }
}
