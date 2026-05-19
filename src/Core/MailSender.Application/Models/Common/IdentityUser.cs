using MailSender.Application.Interfaces.Models;

namespace MailSender.Application.Models.Common
{
    public class IdentityUser : IIdentityUser
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int TenantId { get; set; }
        public string TenantName { get; set; }
        public int TenantApplicationId { get; set; }
        public int UserApplicationId { get; set; }
        public int[] RoleIds { get; set; }
    }
}
