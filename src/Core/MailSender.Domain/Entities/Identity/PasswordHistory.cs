using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class PasswordHistory : AuditableEntity
    {
        public int UserId { get; set; }

        public string PasswordHash { get; set; }

        public User User { get; set; }
    }
}
