using MailSender.Domain.Common;
using static MailSender.Domain.Constants;

namespace MailSender.Domain.Entities.MailSender
{
    public class InboxMessage : BaseEntity
    {
        public Guid Guid { get; set; }
        public MessageType MessageType { get; set; }
        public string DataType { get; set; }
        public string Data { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
