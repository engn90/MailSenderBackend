using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageGroup.RequestModel
{
    [DataContract]
    public class SaveMessageGroupCommandRequest: IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name="id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "mailTemplateId")]
        public int MailTemplateId { get; set; }

        [DataMember(Name = "smsTemplateId")]
        public int SmsTemplateId { get; set; }

        [DataMember(Name = "attachmentTemplateId")]
        public int AttachmentTemplateId { get; set; }

        [DataMember(Name = "isDefault")]
        public bool IsDefault { get; set; }
    }

    public class SaveMessageGroupCommandRequestValidator : AbstractValidator<SaveMessageGroupCommandRequest>
    {
        public SaveMessageGroupCommandRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.MailTemplateId).GreaterThan(default(int));
            RuleFor(x => x.SmsTemplateId).GreaterThan(default(int));
            RuleFor(x => x.AttachmentTemplateId).GreaterThan(default(int));
        }
    }
}
