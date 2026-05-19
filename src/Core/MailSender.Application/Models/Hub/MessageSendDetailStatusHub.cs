namespace MailSender.Application.Models.Hub
{
    public class MessageSendDetailStatusHub
    {
        public int MessageSendDetailId { get; set; }
        public string StatusSystemName { get; set; }
        public string ErrorMsg { get; set; }

        public MessageSendDetailStatusHub(int messageSendDetailId,string status)
        {
            MessageSendDetailId = messageSendDetailId;
            StatusSystemName = status;
        }
        public MessageSendDetailStatusHub(int messageSendDetailId, string status, string errMsg)
        {
            MessageSendDetailId = messageSendDetailId;
            StatusSystemName = status;
            ErrorMsg = errMsg;
        }
    }
}
