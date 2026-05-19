using Identity.WebApi.Models.ViewModels;
using MailSender.Application.Models.Common;

namespace Identity.WebApi.Interfaces
{
    public interface IUserService
    {
        Task<ApplicationResult<Empty>> InsertLdapUsersToIdentityAsync(CancellationToken cancellationToken = default);
        Task<ApplicationResult<List<ClaimVM>>> GetUserClaimsAsync(int userId);
    }
}
