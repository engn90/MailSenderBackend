using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.MailSender
{
    public class TemplateType : BaseEntity
    {
        public string Name { get; set; }
        public string SystemName { get; set; }
    }
}
