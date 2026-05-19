using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.Attribute.RequestModels
{
    [DataContract]
    public class AddAttributeCommandRequest : IRequest<ApplicationResult<int>>
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "isRequired")]
        public bool IsRequired { get; set; }
    }

    public class AddAttributeCommandRequestValidator : AbstractValidator<AddAttributeCommandRequest>
    {
        public AddAttributeCommandRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage($"Name is could not be empty");
        }
    }
}
