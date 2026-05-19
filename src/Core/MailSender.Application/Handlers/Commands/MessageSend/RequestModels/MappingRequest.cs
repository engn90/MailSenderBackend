using FluentValidation;
using System.Runtime.Serialization;

namespace MailSender.Application.Handlers.Commands.MessageSend.RequestModels
{
    [DataContract]
    public class MappingRequest
    {
        [DataMember(Name = "attributeId")]
        public int AttributeId { get; set; }

        [DataMember(Name = "columnName")]
        public string ColumnName { get; set; }
    }

    public class MappingRequestValidator: AbstractValidator<MappingRequest>
    {
        public MappingRequestValidator()
        {
            RuleFor(x => x.AttributeId).GreaterThan(default(int));
            RuleFor(x => x.ColumnName).NotEmpty();
        }
    }
}   
