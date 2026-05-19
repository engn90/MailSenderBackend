using FluentValidation;
using MailSender.Application.Handlers.Queries.Template.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Queries.Template.RequestModel
{
    [DataContract]

    public class GetTemplateByIdRequest: IRequest<ApplicationResult<GetTemplateByIdVM>>
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }
    }

    public class GetTemplateByIdRequestValidator : AbstractValidator<GetTemplateByIdRequest>
    {
        public GetTemplateByIdRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(default(int)).WithMessage("Id is could not be empty");
        }
    }
}

