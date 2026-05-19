using MailSender.Application.Handlers.Queries.Attribute.Dto;

namespace MailSender.Application.Handlers.Commands.MessageSend.ViewModel
{
    public class AddMessageSendVM
    {
        public int MessageSendId { get; set; }
        public List<AttributeDto> Attributes { get; set; }
        public List<ColumnMapping> ColumnMappings { get; set; }
    }
}
