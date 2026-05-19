using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class UserApplication : AuditableEntity
    {
        public int UserId { get; set; }

        public User User { get; set; }

        public int TenantApplicationId { get; set; }

        public string PreferredLanguage { get; set; }

        public IList<UserRole> UserRoles { get; set; }
    }
}
