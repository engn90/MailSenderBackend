using MailSender.Application.Interfaces.DataAccess.NoSql;
using MailSender.Application.Models.Service;

namespace MailSender.Application.Models.NoSql.Collections
{
    public class MessageSendDetailCollection: ICollection
    {
        public int index { get; set; }
        public int MessageSendId { get; set; }
        public int MessageGroupId { get; set; }
        public int MessageSendDetailId { get; set; }
        public int MessageSendDetailContentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string CellPhone { get; set; }
        public string StatusSystemName { get; set; }
        public string PdfCode { get; set; }
        public List<AttributeMapping> AttributeMappings { get; set; }
        public string ErrorMsg { get; set; }

        public MessageSendDetailCollection()
        {

        }
        public MessageSendDetailCollection(int messageSendId, int messageGroupId)
        {
            MessageSendId = messageSendId;
            MessageGroupId = messageGroupId;
        }
        public MessageSendDetailCollection(string errMsg)
        {
            ErrorMsg = errMsg;
        }
        public MessageSendDetailCollection(int messageSendId, string errMsg)
        {
            MessageSendId = messageSendId;
            ErrorMsg = errMsg;
        }
    }
}
