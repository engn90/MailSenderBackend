using MailSender.Application.Contracts.Interfaces;

namespace MailSender.Application.Contracts.Models.Events
{
    public class MessageSendStartedEvent: IEvent
    {
        public Guid GuidId { get; init; }
        public DateTime OccurredOn { get; init; }
        public int MessageSendId { get; set; }

        public MessageSendStartedEvent(int messageSendId)
        {
            MessageSendId = messageSendId;
            GuidId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }
    }
}
