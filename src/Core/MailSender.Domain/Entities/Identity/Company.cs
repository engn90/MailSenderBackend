using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class Company : AuditableEntity
    {
        public string Name { get; set; }

        public int TenantId { get; set; }
        public int? ReferenceId { get; set; }
        public IList<UserCompany> UserCompanies { get; set; }
    }
}
