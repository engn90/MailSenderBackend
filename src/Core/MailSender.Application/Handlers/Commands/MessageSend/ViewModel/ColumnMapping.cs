using MailSender.Application.Handlers.Queries.Attribute.Dto;

namespace MailSender.Application.Handlers.Commands.MessageSend.ViewModel
{
    public class ColumnMapping
    {
        public string HeaderName { get; set; }
        public AttributeDto Attribute { get; set; }

        public ColumnMapping()
        {

        }
        public ColumnMapping(string headerName)
        {
            HeaderName = headerName;
        }
    }
}
