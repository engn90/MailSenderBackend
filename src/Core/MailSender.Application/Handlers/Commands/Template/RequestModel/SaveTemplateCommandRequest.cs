using FluentValidation;
using MailSender.Application.Models.Common;
using MediatR;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.Template.RequestModel
{
    [DataContract]
    public class SaveTemplateCommandRequest : IRequest<ApplicationResult<Empty>>
    {
        [DataMember(Name="id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "content")]
        public string Content { get; set; }

        [DataMember(Name = "templateTypeId")]
        public int TemplateTypeId { get; set; }

        [DataMember(Name = "attributeIdList")]
        public List<int> AttributeIdList { get; set; }
    }

    public class SaveTemplateCommandRequestValidator : AbstractValidator<SaveTemplateCommandRequest>
    {
        public SaveTemplateCommandRequestValidator()
        {
            RuleFor(x=>x.Name).NotEmpty();
            RuleFor(x=>x.Content).NotEmpty();
        }
    }
}
