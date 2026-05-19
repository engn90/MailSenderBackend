using MailSender.Application.Handlers.Queries.Attribute.Dto;

namespace MailSender.Application.Handlers.Queries.Attribute.ViewModels
{
    public class GetAttributeListVm
    {
        public IList<AttributeDto> AttributeList { get; set; }
        public int Count { get; set; }
    }
}
