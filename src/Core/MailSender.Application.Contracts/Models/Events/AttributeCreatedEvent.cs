using MailSender.Application.Contracts.Interfaces;

namespace MailSender.Application.Contracts.Models.Events
{
    public class AttributeCreatedEvent : IEvent
    {
        public Guid GuidId { get; init; }
        public DateTime OccurredOn { get; init; }
        public string Name { get; set; }
        public bool IsRequired { get; set; }
        public AttributeCreatedEvent()
        {
            GuidId = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
        }


    }
}
