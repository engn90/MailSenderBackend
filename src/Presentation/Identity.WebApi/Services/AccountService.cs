using Identity.WebApi.Interfaces;
using Identity.WebApi.Models;
using Identity.WebApi.Models.Requests;
using Identity.WebApi.Models.ViewModels;
using IdentityModel.Client;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.Identity;
using MailSender.Application.Interfaces.DataAccess;

namespace Identity.WebApi.Services
{
    public class AccountService : IAccountService
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILdapService _ldapService;
        private readonly IUnitOfWork _unitOfWork;
        public AccountService(ILdapService ldapService, IHttpClientFactory clientFactory, IUnitOfWork unitOfWork, IConfiguration config)
        {
            _ldapService = ldapService;
            _clientFactory = clientFactory;
            _config = config;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApplicationResult<InternalLoginVM>> InternalLoginAsync(InternalLoginRequest request, CancellationToken cancellation = default)
        {
            var userRepo = _unitOfWork.GetRepositoryAsync<User>();
            var user = await userRepo.SingleAsync(x => (x.DomainUserName == request.DomainUserName && x.IsExternalUser == false), disableTracking: false, cancellationToken: cancellation);

            if (user == null)
                return ApplicationResult<InternalLoginVM>.NotAuth("Incorrect domain name or password.");

            //var response = _ldapService.Login(request.DomainUserName, request.Password);
            //if (!response.IsAuthenticated)
            //{
            //    await UpdateUserAccessFailedCount(user, cancellation: cancellation);
            //    return ApplicationResult<InternalLoginVM>.NotAuth("Authentication fail.Incorrect email or password");
            //}

            var tokenResponse = await GetPasswordTokenAsync(user.Email, request.Password, cancellation);
            if (tokenResponse.IsError)
            {
                await UpdateUserAccessFailedCount(user, cancellation: cancellation);
                return ApplicationResult<InternalLoginVM>.NotAuth(tokenResponse.Error, tokenResponse.ErrorDescription);
            }

            await UpdateUserAccessFailedCount(user, true, cancellation);

            var result = new InternalLoginVM()
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresIn = tokenResponse.ExpiresIn
            };
            return ApplicationResult<InternalLoginVM>.Success(result);
        }
        public ApplicationResult<List<LdapUser>> GetLdapUsers()
        {
            var result = _ldapService.GetAllUsers();
            if (result.IsError)
                return ApplicationResult<List<LdapUser>>.Fail(result.Exception?.Message, result.ErrorMsg);

            return ApplicationResult<List<LdapUser>>.Success(result.LdapUsers);
        }
        private async Task UpdateUserAccessFailedCount(User user, bool isSuccess = false, CancellationToken cancellation = default)
        {
            var userRepo = _unitOfWork.GetRepositoryAsync<User>();
            if (isSuccess)
            {
                user.LastLoginDate = DateTime.UtcNow;
                user.AccessFailedCount = 0;
            }
            else
            {
                user.AccessFailedCount++;
            }
            await userRepo.UpdateAsync(user, cancellation);
            await _unitOfWork.SaveChangesAsync(cancellation);
        }
        private async Task<TokenResponse> GetPasswordTokenAsync(string userMail, string password, CancellationToken cancellationToken = default)
        {
            TokenResponse tokenResponse;
            using (HttpClient client = _clientFactory.CreateClient())
            {
                tokenResponse = await client.RequestPasswordTokenAsync(
                new PasswordTokenRequest
                {
                    Address = _config.GetValue<string>("IdentityServer4:TokenEndpointUrl"),
                    ClientId = _config.GetValue<string>("IdentityServer4:Clients:MailSender:ClientId"),
                    ClientSecret = _config.GetValue<string>("IdentityServer4:Clients:MailSender:ClientSecret"),
                    Scope = _config.GetValue<string>("IdentityServer4:Clients:MailSender:Scope"),
                    UserName = userMail,
                    Password = password
                },
                cancellationToken);
            }
            return tokenResponse;
        }
    }
}
