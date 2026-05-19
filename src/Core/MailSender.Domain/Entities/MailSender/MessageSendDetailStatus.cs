using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageSendDetailStatus : BaseEntity
    {
        public string Name { get; set; }
        public string SystemName { get; set; }
    }
}
