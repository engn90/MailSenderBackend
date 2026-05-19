using MailSender.Domain.Common;
using static MailSender.Domain.Constants;

namespace MailSender.Domain.Entities.MailSender
{
    public class OutboxMessage : BaseEntity
    {
        public Guid Guid { get; set; }
        public MessageType MessageType { get; set; }
        public string DataType { get; set; }
        public string Data { get; set; }
        public DateTime OccurredOn { get; set; }
        public int RetryCount { get; set; }
        public OutboxMessageState MessageState { get; set; }
        public DateTime? ProcessedDate { get; private set; }

        public void MarkMessageAsFailed()
        {
            ProcessedDate = DateTime.UtcNow;
            MessageState = OutboxMessageState.PublishFailed;
            RetryCount++;
        }

        public void MarkMessageAsPublished()
        {
            ProcessedDate = DateTime.UtcNow;
            MessageState = OutboxMessageState.Published;
            RetryCount++;
        }
    }
}
