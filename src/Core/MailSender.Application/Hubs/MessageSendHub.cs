using MailSender.Application.Models.Hub;
using Microsoft.AspNetCore.SignalR;

namespace MailSender.Application.Hubs
{
    public class MessageSendHub : Hub<IMessageSendHub>
    {
        public async Task MessageSendStatusUpdated(MessageSendStatusHub statusUpdate)
        {
            await Clients.Others.MessageSendStatusUpdated(statusUpdate);
        }
        public async Task MessageSendDetailStatusUpdated(MessageSendDetailStatusHub statusUpdate)
        {
            await Clients.Others.MessageSendDetailStatusUpdated(statusUpdate);
        }
    }
}
