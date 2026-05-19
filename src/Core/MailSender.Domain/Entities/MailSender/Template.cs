using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class Template : AuditableEntity
    {
        public string Name { get; set; }
        public string Content { get; set; }
        public int TemplateTypeId { get; set; }
        public TemplateType? TemplateType { get; set; }
        public IList<TemplateAttribute>? TemplateAttributes { get; set; }
    }
}
