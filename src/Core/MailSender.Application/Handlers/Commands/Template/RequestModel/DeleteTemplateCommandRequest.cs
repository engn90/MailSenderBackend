using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.Template.RequestModel
{
    [DataContract]
    public class DeleteTemplateCommandRequest : IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }
    }

    public class DeleteTemplateCommandRequestValidator : AbstractValidator<DeleteTemplateCommandRequest>
    {
        public DeleteTemplateCommandRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(default(int)).WithMessage("Id is could not be empty");
        }
    }
}
