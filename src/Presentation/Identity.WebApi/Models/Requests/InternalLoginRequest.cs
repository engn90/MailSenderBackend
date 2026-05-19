using FluentValidation;
using System.Runtime.Serialization;

namespace Identity.WebApi.Models.Requests
{
    public class InternalLoginRequest
    {
        [DataMember]
        public string DomainUserName { get; set; }

        [DataMember]
        public string Password { get; set; }
    }

    public class InternalLoginRequestValidator : AbstractValidator<InternalLoginRequest>
    {
        public InternalLoginRequestValidator()
        {
            RuleFor(x => x.DomainUserName)
                .NotNull().WithMessage("DomainUserName is could not be empty")
                .NotEmpty().WithMessage("DomainUserName is could not be empty");

            RuleFor(x => x.Password)
                .NotNull().WithMessage("Password is could not be empty")
                .NotEmpty().WithMessage("Password is could not be empty");
        }
    }
}
