using MailSender.Application.Interfaces.DataAccess.NoSql;

namespace MailSender.Application.Models.NoSql.Collections
{
    public class MessageSendCollection: ICollection
    {
        public int MessageSendId { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndData { get; set; }
    }
}
