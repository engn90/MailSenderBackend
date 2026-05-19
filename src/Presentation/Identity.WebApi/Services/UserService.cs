using AutoMapper;
using Identity.WebApi.Interfaces;
using Identity.WebApi.Models.ViewModels;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.Identity;
using MailSender.Persistence.EntityFrameworkCore;
using System.Transactions;

namespace Identity.WebApi.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILdapService _ldapService;
        private readonly IMapper _mapper;
        public UserService(IUnitOfWork unitOfWork, ILdapService ldapService, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _ldapService = ldapService;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<ApplicationResult<Empty>> InsertLdapUsersToIdentityAsync(CancellationToken cancellationToken = default)
        {
            var ldapUsersResponse = _ldapService.GetAllUsers();
            if (ldapUsersResponse.IsError)
                return ApplicationResult<Empty>.Fail();

            int tenantId = _configuration.GetValue<int>("Project:TenantId");
            string tenantName = _configuration.GetValue<string>("Project:TenantName");
            int tenantAppId = _configuration.GetValue<int>("Project:TenantApplicationId");
            var userRepo = _unitOfWork.GetRepositoryAsync<User>();

        
            foreach (var ldapUser in ldapUsersResponse.LdapUsers)
            {
                var existUser = await userRepo.SingleAsync(x => x.DomainUserName == ldapUser.DomainName);
                if (existUser != null)
                    continue;

                var newUser = new User()
                {
                    TenantId = tenantId,
                    TenantName = tenantName,
                    Email = ldapUser.Email,
                    DomainUserName = ldapUser.DomainName,
                    PasswordHash = string.Empty,
                    UserStatusTypeId = (int)MailSender.Domain.Constants.UserStatusType.Active,
                    FirstName = ldapUser.FirstName,
                    LastName = ldapUser.LastName,
                    IsExternalUser = false,
                    TimeZoneId = "Europe/Istanbul"
                };
                await CreateInternalUserAsync(newUser, tenantAppId, cancellationToken);
            }
            return ApplicationResult<Empty>.Success();
        }
        public async Task<ApplicationResult<List<ClaimVM>>> GetUserClaimsAsync(int userId)
        {
            if (userId == 0)
                return ApplicationResult<List<ClaimVM>>.Fail("userId is could not be empty");

            int applicationId = _configuration.GetValue<int>("Project:ApplicationId");
            int tenantAppId = _configuration.GetValue<int>("Project:TenantApplicationId");

            IQueryable<UserApplication> userApplications = _unitOfWork.GetRepositoryAsync<UserApplication>().TableNoTracking;
            IQueryable<UserRole> userRoles = _unitOfWork.GetRepositoryAsync<UserRole>().TableNoTracking;
            IQueryable<Role> roles = _unitOfWork.GetRepositoryAsync<Role>().TableNoTracking;
            IQueryable<RoleClaim> roleClaim = _unitOfWork.GetRepositoryAsync<RoleClaim>().TableNoTracking;
            IQueryable<Claim> claim = _unitOfWork.GetRepositoryAsync<Claim>().TableNoTracking;

            var claimList = await (from ua in userApplications
                                   join ur in userRoles on ua.Id equals ur.UserApplicationId
                                   join r in roles on ur.RoleId equals r.Id
                                   join rc in roleClaim on r.Id equals rc.RoleId
                                   join c in claim on rc.ClaimId equals c.Id
                                   where ua.TenantApplicationId == tenantAppId && ua.UserId == userId
                                   select c).ExecuteQuery();

            var resultData = _mapper.Map<List<Claim>, List<ClaimVM>>(claimList);
            return ApplicationResult<List<ClaimVM>>.Success(resultData);
        }
        private async Task CreateInternalUserAsync(User user, int tenantAppId, CancellationToken cancellationToken)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled))
            {
                var savedUser = await SaveNewInteranlUserAsync(user, cancellationToken);
                var savedUserApp = await SaveUserApplicationAsync(savedUser.Id, tenantAppId, cancellationToken);
                List<UserRole> userRoles = new List<UserRole>() {
                    new UserRole()
                    {
                        RoleId = (int)MailSender.Domain.Constants.Role.Admin,
                        UserApplicationId = savedUserApp.Id,
                    }
                };
                await SaveUserRoleAsync(userRoles, cancellationToken);
                scope.Complete();
            }
        }
        
        private async Task<User> SaveNewInteranlUserAsync(User user, CancellationToken cancellationToken)
        {
            var userRepo = _unitOfWork.GetRepositoryAsync<User>();
            var savedUser = await userRepo.AddAsync(user, cancellationToken);
            if (savedUser == null)
                throw new ApplicationException($"Unhandled error occurred while adding internal user.User Domain Name : {user.DomainUserName}");
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return savedUser;
        }

        private async Task<UserApplication> SaveUserApplicationAsync(int userId, int tenantAppId, CancellationToken cancellationToken)
        {
            var userAppRepo = _unitOfWork.GetRepositoryAsync<UserApplication>();

            var userApplication = new UserApplication
            {
                UserId = userId,
                TenantApplicationId = tenantAppId,
                PreferredLanguage = "en"
            };

            var savedUserApp = await userAppRepo.AddAsync(userApplication, cancellationToken);
            if (savedUserApp == null)
                throw new ApplicationException($"Unhandled error occurred while adding user application.User Id : {userId}");
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return savedUserApp;
        }

        private async Task SaveUserRoleAsync(List<UserRole> userRoles, CancellationToken cancellationToken)
        {
            var userRoleRepo = _unitOfWork.GetRepositoryAsync<UserRole>();
            await userRoleRepo.AddAsync(userRoles, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
