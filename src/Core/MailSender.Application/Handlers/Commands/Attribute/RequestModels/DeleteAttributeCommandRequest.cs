using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.Attribute.RequestModels
{
    [DataContract]
    public class DeleteAttributeCommandRequest : IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }
    }
    public class DeleteAttributeCommandRequestValidator : AbstractValidator<DeleteAttributeCommandRequest>
    {
        public DeleteAttributeCommandRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(default(int)).WithMessage("Id is could not be empty");
        }
    }
}
