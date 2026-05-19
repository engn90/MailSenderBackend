namespace MailSender.Application.Handlers.Queries.Template.Dto
{
    public class TemplateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public int TemplateTypeId { get; set; }
        public string TemplateTypeName { get; set; }
        public string TemplateTypeSystemName { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
