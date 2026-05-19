using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class TemplateAttribute : AuditableEntity
    {
        public int TemplateId { get; set; }
        public int AttributeId { get; set; }
        public Template? Template { get; set; }
        public Attribute? Attribute { get; set; }
    }
}
