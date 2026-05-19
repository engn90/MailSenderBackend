using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class MessageSend : AuditableEntity
    {
        public int MessageGroupId { get; set; }
        public int MessageSendStatusId { get; set; }
        public string UploadedFilePath { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsScheduled { get; set; }
        public string? ScheduleCron { get; set; }
        public string? ErrorMessage { get; set; }
        public MessageGroup? MessageGroup { get; set; }
        public MessageSendStatus? MessageSendStatus { get; set; }
        public IList<MessageSendDetail>? MessageSendDetails { get; set; }
        public IList<MappedColumns>? MappedColumns { get; set; }

    }
}
