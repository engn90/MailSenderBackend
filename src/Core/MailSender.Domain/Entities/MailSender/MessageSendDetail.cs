using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageSendDetail : BaseEntity
    {
        public int MessageSendId { get; set; }
        public int MessageSendDetailStatusId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? CellPhone { get; set; }
        public string? Password { get; set; }
        public DateTime? SendingDate { get; set; }
        public string? ErrorMessage { get; set; }
        public MessageSend? MessageSend { get; set; }
        public MessageSendDetailContent? MessageSendDetailContent { get; set; }
        public MessageSendDetailStatus? MessageSendDetailStatus { get; set; }
    }
}
