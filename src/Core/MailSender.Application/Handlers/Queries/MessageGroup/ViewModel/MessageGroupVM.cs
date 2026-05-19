namespace MailSender.Application.Handlers.Queries.MessageGroup.ViewModel
{
    public class MessageGroupVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MailTemplateId { get; set; }
        public string MailTemplateName { get; set; }
        public int SmsTemplateId { get; set; }
        public string SmsTemplateName { get; set; }
        public int AttachmentTemplateId { get; set; }
        public string AttachmentTemplateName { get; set; }
        public bool IsDefault { get; set; }
    }
}
