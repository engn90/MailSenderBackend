using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class Claim : AuditableEntity
    {
        public string Name { get; set; }

        public int ApplicationId { get; set; }
    }
}
