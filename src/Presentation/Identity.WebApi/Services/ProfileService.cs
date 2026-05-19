using IdentityServer4.Extensions;
using IdentityServer4.Models;
using IdentityServer4.Services;
using MailSender.Domain.Entities.Identity;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using MailSender.Application.Interfaces.DataAccess;

namespace Identity.WebApi.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ProfileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task GetProfileDataAsync(ProfileDataRequestContext context)
        {
            int userId = Convert.ToInt32(context.Subject.GetSubjectId());
            var userRepo = _unitOfWork.GetRepositoryAsync<User>();
            var user = await userRepo.GetByIdAsync(userId);
            if (user == null)
                throw new ApplicationException("User authentication fail");

            var claims = new List<System.Security.Claims.Claim>
            {
               new System.Security.Claims.Claim(JwtRegisteredClaimNames.Email, user.Email),
               new System.Security.Claims.Claim("firstName", Convert.ToBase64String(Encoding.UTF8.GetBytes(user.FirstName))),
               new System.Security.Claims.Claim("lastName", Convert.ToBase64String(Encoding.UTF8.GetBytes(user.LastName))),
               new System.Security.Claims.Claim("tenantId", user.TenantId.ToString())
            };

            if (!string.IsNullOrEmpty(user.TenantName))
                claims.Add(new System.Security.Claims.Claim("tenantName", user.TenantName));

            var userRoleClaims = await GetUserRoleClaims(user.Id);
            if (userRoleClaims != null && userRoleClaims.Count > 0)
            {
                claims.AddRange(userRoleClaims);
            }

            context.IssuedClaims = claims;
        }

        public async Task IsActiveAsync(IsActiveContext context)
        {
            int userId = Convert.ToInt32(context.Subject.GetSubjectId());

            var userRepo = _unitOfWork.GetRepositoryAsync<User>();
            var user = await userRepo.GetByIdAsync(userId);
            bool isActive = user?.UserStatusTypeId == (int)MailSender.Domain.Constants.UserStatusType.Active;
            context.IsActive = isActive;
        }

        private async Task<List<System.Security.Claims.Claim>> GetUserRoleClaims(int userId, CancellationToken cancellation = default)
        {
            var userAppRepo = _unitOfWork.GetRepositoryAsync<UserApplication>();
            var userApplication = await userAppRepo.SingleAsync(x => x.UserId == userId, includes: (x => x.UserRoles));

            if (userApplication == null)
                return null;

            var claims = new List<System.Security.Claims.Claim>()
            {
                new System.Security.Claims.Claim("tenantApplicationId", userApplication.TenantApplicationId.ToString()),
                new System.Security.Claims.Claim("userApplicationId", userApplication.Id.ToString()),
            };

            if (userApplication.UserRoles != null && userApplication.UserRoles.Count > 0)
            {
                foreach (var role in userApplication.UserRoles)
                {
                    claims.Add(new System.Security.Claims.Claim("roleIds", role.Id.ToString()));
                }
            }

            return claims;
        }
    }
}
