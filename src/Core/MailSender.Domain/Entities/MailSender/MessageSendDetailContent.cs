using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageSendDetailContent : BaseEntity
    {
        public int MessageSendDetailId { get; set; }
        public string Mail { get; set; }
        public bool IsMailSend { get; set; }
        public DateTime? MailSendDate { get; set; }
        public string? MailSendError { get; set; }
        public string Sms { get; set; }
        public bool IsSmsSend { get; set; }
        public DateTime? SmsSendDate { get; set; }
        public string? SmsSendError { get; set; }
        public string AttachFilePath { get; set; }

        public MessageSendDetail? MessageSendDetail { get; set; }
    }
}
