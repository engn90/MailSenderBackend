using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class RoleClaim : AuditableEntity
    {
        public int RoleId { get; set; }

        public Role Role { get; set; }

        public int ClaimId { get; set; }

        public Claim Claim { get; set; }
    }
}
