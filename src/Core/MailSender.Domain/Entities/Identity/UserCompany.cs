using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public  class UserCompany : AuditableEntity
    {
        public int UserId { get; set; }

        public User User { get; set; }

        public int CompanyId { get; set; }

        public Company Company { get; set; }
    }
}
