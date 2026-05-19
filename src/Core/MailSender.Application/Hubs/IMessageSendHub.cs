using MailSender.Application.Models.Hub;

namespace MailSender.Application.Hubs
{
    public interface IMessageSendHub
    {
        Task MessageSendStatusUpdated(MessageSendStatusHub statusUpdate);
        Task MessageSendDetailStatusUpdated(MessageSendDetailStatusHub statusUpdate);
    }
}
