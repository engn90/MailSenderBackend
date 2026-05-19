namespace MailSender.Application.Models.Hub
{
    public class MessageSendStatusHub
    {
        public int MessageSendId { get; set; }
        public string StatusName { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public MessageSendStatusHub()
        {

        }
        public MessageSendStatusHub(int messageSendId, string statusName)
        {
            MessageSendId = messageSendId;
            StatusName = statusName;
        }

        public MessageSendStatusHub(int messageSendId, string statusName, string errMsg)
        {
            MessageSendId = messageSendId;
            StatusName = statusName;
            ErrorMessage = errMsg;
        }
    }
}
