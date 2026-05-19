using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class UserRole : AuditableEntity
    {
        public int UserApplicationId { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public UserApplication UserApplication { get; set; }
    }
}
