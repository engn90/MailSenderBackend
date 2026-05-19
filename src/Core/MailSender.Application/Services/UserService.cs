using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.Identity;

namespace MailSender.Application.Services
{
    public class UserService: IUserService
    {
        private readonly IUnitOfWork<IIdentityDbContext> _userUnitOfWork;
        public UserService(IUnitOfWork<IIdentityDbContext> userUnitOfWork)
        {
            _userUnitOfWork = userUnitOfWork;
        }

        public async Task<ApplicationResult<User>> GetUserByUserName(string userName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(userName))
                return ApplicationResult<User>.Fail($"Could not be found user. User Name : {userName}");

            var userRepo = _userUnitOfWork.GetRepositoryAsync<User>();
            var userEntity = await userRepo.SingleAsync(x => x.DomainUserName == userName, cancellationToken: cancellationToken);
            if (userEntity == null)
                return ApplicationResult<User>.Fail($"Could not be found user. User Name : {userName}");

            return ApplicationResult<User>.Success(userEntity);
        }
    }
}
