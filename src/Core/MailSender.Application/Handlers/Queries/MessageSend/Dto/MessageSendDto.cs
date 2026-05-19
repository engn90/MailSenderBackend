namespace MailSender.Application.Handlers.Queries.MessageSend.Dto
{
    public class MessageSendDto
    {
        public int Id { get; set; }
        public int MessageGroupId { get; set; }
        public string MessageGroupName { get; set; }
        public int MessageSendStatusId { get; set; }
        public string MessageSendStausSysatemName { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
