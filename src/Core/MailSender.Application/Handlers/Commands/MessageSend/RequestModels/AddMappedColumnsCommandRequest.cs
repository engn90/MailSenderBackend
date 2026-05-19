using FluentValidation;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class AddMappedColumnsCommandRequest : IRequest<ApplicationResult<AddMappedColumnsVM>>
    {
        [DataMember(Name = "messageSendId")]
        public int MessageSendId { get; set; }

        [DataMember(Name = "columnMappingList")]
        public List<MappingRequest> ColumnMappingList { get; set; }

    }

    public class AddMappedColumnsCommandRequestValidator : AbstractValidator<AddMappedColumnsCommandRequest>
    {
        public AddMappedColumnsCommandRequestValidator()
        {
            RuleFor(x => x.MessageSendId).GreaterThan(default(int));
            RuleForEach(x => x.ColumnMappingList).SetValidator(new MappingRequestValidator());
        }
    }
}
