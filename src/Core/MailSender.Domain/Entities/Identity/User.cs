using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class User : AuditableEntity
    {
        public int Id { get; set; }

        public int TenantId { get; set; }

        public string? TenantName { get; set; }

        public string Email { get; set; }

        public string? PasswordHash { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string? PhoneNumber { get; set; }

        public int UserStatusTypeId { get; set; }

        public bool IsExternalUser { get; set; }

        public byte? AccessFailedCount { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public DateTime? LastPasswordUpdateDate { get; set; }

        public string? TimeZoneId { get; set; }

        public byte PasswordResetCount { get; set; }

        public string? DomainUserName { get; set; }
        public byte[] RowVersionatedOn { get; set; }

        public IList<PasswordHistory> PasswordHistories { get; set; }

        public UserStatusType UserStatusType { get; set; }

        public IList<UserApplication> UserApplications { get; set; }

        public IList<UserCompany> UserCompanies { get; set; }
    }
}
