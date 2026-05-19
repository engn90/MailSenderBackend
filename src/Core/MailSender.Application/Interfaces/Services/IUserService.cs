using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.Identity;

namespace MailSender.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<ApplicationResult<User>> GetUserByUserName(string userName, CancellationToken cancellationToken);
    }
}
