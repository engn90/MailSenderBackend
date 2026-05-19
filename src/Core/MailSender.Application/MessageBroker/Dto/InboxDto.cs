using MailSender.Application.Contracts.Interfaces;
using MailSender.Application.Extensions;
using static MailSender.Domain.Constants;

namespace MailSender.Application.MessageBroker.Dto
{
    public class InboxDto
    {
        public Guid Guid { get; set; }
        public MessageType MessageType { get; set; }
        public string DataType { get; set; }
        public string Data { get; set; }
        public DateTime CreationDate { get; set; }

        private InboxDto()
        {

        }

        private InboxDto(string dataType, string data, IMessage message)
        {
            Guid = message.GuidId;
            MessageType = GetType(message);
            DataType = dataType;
            Data = data;
            CreationDate = DateTime.UtcNow;
        }
        public static InboxDto Create(IMessage message)
        {
            var dataType = string.Concat(message.GetType().FullName, ", ", message.GetType().Assembly.GetName().Name);
            var data = message.ToJson();
            return new InboxDto(dataType, data, message);
        }
        private MessageType GetType(IMessage message) => message switch
        {
            IEvent => MessageType.Event,
            ICommand => MessageType.Command,
            _ => MessageType.None,
        };
    }
}
