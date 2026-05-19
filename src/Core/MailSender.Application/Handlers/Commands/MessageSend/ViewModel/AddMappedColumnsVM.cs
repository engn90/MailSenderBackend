namespace MailSender.Application.Handlers.Commands.MessageSend.ViewModel
{
    public  class AddMappedColumnsVM
    {
        public int MessageSendId { get; set; }
        public string FileName { get; set; }
        public string MessageGroupName { get; set; }
        public int MailTemplateId { get; set; }
        public string MailTemplateName { get; set; }
        public int SmsTemplateId { get; set; }
        public string SmsTemplateName { get; set; }
        public int AttachmentTemplateId { get; set; }
        public string AttachmentTemplateName { get; set; }
        public List<ColumnMapping> ColumnMappings { get; set; }
    }
}
