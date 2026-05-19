using IdentityModel;
using IdentityServer4.Validation;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Domain.Entities.Identity;

namespace Identity.WebApi.Security
{
    public class ResourceOwnerPasswordValidator : IResourceOwnerPasswordValidator
    {
        private readonly IUnitOfWork _unitOfWork;
        public ResourceOwnerPasswordValidator(IUnitOfWork unitOfWork) => (_unitOfWork) = unitOfWork;

        public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
        {
            var userRepo = _unitOfWork.GetRepositoryAsync<User>();
            var user = await userRepo.SingleAsync(x=>x.Email.Equals(context.UserName));
            if (user != null) 
            {
                context.Result = new GrantValidationResult(user.Id.ToString(), OidcConstants.AuthenticationMethods.Password);
            }
        }
    }
}
