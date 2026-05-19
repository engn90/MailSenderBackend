using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageGroup.RequestModel
{
    [DataContract]
    public class DeleteMessageGroupCommandRequest:IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }
    }
    public class DeleteMessageGroupCommandRequestValidator : AbstractValidator<DeleteMessageGroupCommandRequest>
    {
        public DeleteMessageGroupCommandRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(default(int)).WithMessage("Id is could not be empty");
        }
    }
}
