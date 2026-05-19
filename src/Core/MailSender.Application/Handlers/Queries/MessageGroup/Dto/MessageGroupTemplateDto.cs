namespace MailSender.Application.Handlers.Queries.MessageGroup.Dto
{
    public class MessageGroupTemplateDto
    {
        public int Id { get; set; }
        public int MessageGroupId { get; set; }
        public string MessageGroupName { get; set; }
        public bool MessageGroupIsDefault { get; set; }
        public int TemplateId { get; set; }
        public string TemplateName { get; set; }
        public int TemplateTypeId { get; set; }

    }
}
