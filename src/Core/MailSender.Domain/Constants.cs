namespace MailSender.Domain
{
    public class Constants
    {
        public enum MessageType
        {
            None = 0,

            Event = 1,

            Command = 2
        }

        public enum OutboxMessageState
        {
            None = 0,

            NotPublished = 1,

            Published = 2,

            PublishFailed = 3
        }
        public enum UserStatusType
        {
            Active = 1,
            Registered = 2,
            Passive = 3,
            Locked = 4
        }

        public enum ScheduleType
        {
            Now = 1,
            Delay = 2
        }
        public enum Role
        {
            Admin = 1
        }
        public sealed class MessageSendStatusSystemName
        {
            public const string Initial = "Init";
            public const string MappedColumns = "MappedColumns";
            public const string Scheduled = "Scheduled";
            public const string Waiting = "Waiting";
            public const string Started = "Started";
            public const string Paused = "Paused";
            public const string Cancelled = "Cancelled";
            public const string Completed = "Completed";
            public const string Failed = "Failed";
        }

        public sealed class MessageSendDetailStatusSystemName
        {
            public const string Initial = "Init";
            public const string Generated = "Generated";
            public const string Sending = "Sending";
            public const string Cancelled = "Cancelled";
            public const string Completed = "Completed";
            public const string Paused = "Paused";
            public const string Failed = "Failed";
            public const string Start = "Start";
        }
        public sealed class TemplateTypeSystemName
        {
            public const string Mail = "Mail";
            public const string Sms = "Sms";
            public const string Attachment = "Attachment";
        }

        public sealed class EncryptCodes
        {
            public const string MailSmsVerification = "b14ca5898a4e4133bbce2ea2315a1916";
            public const string PdfOwnerCode = "1QAZ2WSX";
        }

        public sealed class DefaultAttributeName
        {
            public const string UserName = "UserName";
        }
    }
}
