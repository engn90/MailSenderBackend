using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class Role : AuditableEntity
    {
        public int ParentId { get; set; }

        public int TenantApplicationId { get; set; }

        public string Name { get; set; }

        public IList<UserRole> UserRoles { get; set; }
        public IList<RoleClaim> RoleClaims { get; set; }
    }
}
