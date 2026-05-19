using Identity.WebApi.Models;
using Identity.WebApi.Models.Requests;
using Identity.WebApi.Models.ViewModels;
using MailSender.Application.Models.Common;

namespace Identity.WebApi.Interfaces
{
    public interface IAccountService
    {
        Task<ApplicationResult<InternalLoginVM>> InternalLoginAsync(InternalLoginRequest request, CancellationToken cancellation = default);
        ApplicationResult<List<LdapUser>> GetLdapUsers();
    }
}
