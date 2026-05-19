using MailSender.Domain.Entities.MailSender;
using static MailSender.Domain.Constants;
using Attribute = MailSender.Domain.Entities.MailSender.Attribute;

namespace MailSender.Persistence.EntityFrameworkCore.Seed
{
    public static class MailSenderInitialData
    {
        public static IEnumerable<Attribute> Attributes() =>
            new Attribute[]
            {
                new Attribute()
                {
                    Name = DefaultAttributeName.UserName
                }
            };
        public static IEnumerable<TemplateType> TemplateTypes() =>
            new TemplateType[]
            {
                new TemplateType
                {
                    Name = "Mail",
                    SystemName = TemplateTypeSystemName.Mail
                },
                new TemplateType
                {
                    Name = "Sms",
                    SystemName = TemplateTypeSystemName.Sms
                },
                new TemplateType
                {
                    Name = "Attachment",
                    SystemName = TemplateTypeSystemName.Attachment
                }
            };

        public static IEnumerable<MessageSendStatus> MessageSendStatusList() =>
            new MessageSendStatus[]
            {
                new MessageSendStatus{
                    Name = "Initial",
                    SystemName = MessageSendStatusSystemName.Initial
                },
                new MessageSendStatus{
                    Name = "Mapped Columns",
                    SystemName = MessageSendStatusSystemName.MappedColumns
                },
                new MessageSendStatus{
                    Name = "Scheduled",
                    SystemName = MessageSendStatusSystemName.Scheduled
                },
                new MessageSendStatus{
                    Name = "Started",
                    SystemName = MessageSendStatusSystemName.Started
                },
                new MessageSendStatus{
                    Name = "Paused",
                    SystemName = MessageSendStatusSystemName.Paused
                },
                new MessageSendStatus{
                    Name = "Cancelled",
                    SystemName = MessageSendStatusSystemName.Cancelled
                },
                new MessageSendStatus{
                    Name = "Completed",
                    SystemName = MessageSendStatusSystemName.Completed
                },
                new MessageSendStatus{
                    Name = "Failed",
                    SystemName = MessageSendStatusSystemName.Failed
                },
                new MessageSendStatus{
                    Name = "Waiting",
                    SystemName = MessageSendStatusSystemName.Waiting
                }
            };
        public static IEnumerable<MessageSendDetailStatus> MessageSendDetailStatus() =>
            new MessageSendDetailStatus[]
            {
                new MessageSendDetailStatus
                {
                    Name = "Initial",
                    SystemName = MessageSendDetailStatusSystemName.Initial
                },
                new MessageSendDetailStatus
                {
                    Name = "Sending",
                    SystemName = MessageSendDetailStatusSystemName.Sending
                },
                new MessageSendDetailStatus
                {
                    Name = "Cancelled",
                    SystemName = MessageSendDetailStatusSystemName.Cancelled
                },
                new MessageSendDetailStatus
                {
                    Name = "Completed",
                    SystemName = MessageSendDetailStatusSystemName.Completed
                },
                new MessageSendDetailStatus
                {
                    Name = "Failed",
                    SystemName = MessageSendDetailStatusSystemName.Failed
                },
                new MessageSendDetailStatus
                {
                    Name = "Generated",
                    SystemName = MessageSendDetailStatusSystemName.Generated
                },
                new MessageSendDetailStatus
                {
                    Name = "Paused",
                    SystemName = MessageSendDetailStatusSystemName.Paused
                }
            };
    }
}
