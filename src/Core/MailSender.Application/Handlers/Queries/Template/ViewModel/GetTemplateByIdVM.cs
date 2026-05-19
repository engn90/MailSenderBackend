namespace MailSender.Application.Handlers.Queries.Template.ViewModel
{
    public class GetTemplateByIdVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public int TemplateTypeId { get; set; }
    }
}
