using MailSender.Application.Contracts.Interfaces;

namespace MailSender.Application.Contracts.Models.Events
{
    public class MessageSendDetailContentCreatedEvent: IEvent
    {
        public Guid GuidId { get; init; }
        public DateTime OccurredOn { get; init; }
        public int MessageSendDetailContentId { get; set; }
        public MessageSendDetailContentCreatedEvent(int messageSendDetailContentId)
        {
            GuidId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
            MessageSendDetailContentId = messageSendDetailContentId;
        }
    }
}
