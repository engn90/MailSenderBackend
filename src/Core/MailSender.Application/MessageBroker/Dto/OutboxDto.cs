using MailSender.Application.Contracts.Interfaces;
using MailSender.Application.Extensions;
using static MailSender.Domain.Constants;

namespace MailSender.Application.MessageBroker.Dto
{
    public class OutboxDto
    {
        public Guid Guid { get; private set; }
        public MessageType MessageType { get; private set; }
        public string DataType { get; private set; }
        public string Data { get; private set; }
        public DateTime OccurredOn { get; private set; }
        public int RetryCount { get; set; }
        public OutboxMessageState MessageState { get; private set; }
        public DateTime? ProcessedDate { get; private set; }

        private OutboxDto(string dataType, string data, IMessage message)
        {
            Guid = message.GuidId;
            MessageType = GetType(message);
            DataType = dataType;
            Data = data;
            OccurredOn = message.OccurredOn;
            MessageState = OutboxMessageState.NotPublished;
        }
        private OutboxDto()
        {
        }
        public static OutboxDto Create(IMessage message)
        {

            var dataType = string.Concat(message.GetType().FullName, ", ", message.GetType().Assembly.GetName().Name);
            var data = message.ToJson();

            return new OutboxDto(dataType, data, message);
        }
        private MessageType GetType(IMessage message) => message switch
        {
            IEvent => MessageType.Event,
            ICommand => MessageType.Command,
            _ => MessageType.None,
        };
    }
}
