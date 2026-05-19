using MailSender.Application.Handlers.Queries.Template.Dto;

namespace MailSender.Application.Handlers.Queries.Template.ViewModel
{
    public class GetTemplateListVM
    {
        public IList<TemplateDto> TemplateList { get; set; }
        public int Count { get; set; }
    }
}
