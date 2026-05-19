using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.Attribute.RequestModels
{
    [DataContract]
    public class UpdateAttributeCommandRequest : IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "isRequired")]
        public bool IsRequired { get; set; }
    }

    public class UpdateAttributeCommandRequestValidator : AbstractValidator<UpdateAttributeCommandRequest>
    {
        public UpdateAttributeCommandRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(default(int)).WithMessage("Id is could not be empty");
            RuleFor(x => x.Name).NotEmpty().WithMessage($"Name is could not be empty");
        }
    }
}
