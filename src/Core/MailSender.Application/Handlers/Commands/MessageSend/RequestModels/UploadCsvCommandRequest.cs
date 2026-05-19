using FluentValidation;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class UploadCsvCommandRequest : IRequest<ApplicationResult<UploadCsvVM>>
    {
        [DataMember(Name = "file")]
        public IFormFile File { get; set; }
    }
    public class UploadCsvValidator: AbstractValidator<UploadCsvCommandRequest>
    {
        public UploadCsvValidator()
        {
            RuleFor(x => x.File).NotNull();
        }
    }
}
