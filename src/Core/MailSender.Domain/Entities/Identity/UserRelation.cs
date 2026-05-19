using MailSender.Domain.Common;

namespace MailSender.Domain.Entities.Identity
{
    public class UserRelation : AuditableEntity
    {
        public int UserApplicationId { get; private set; }
        public int UserRelationTypeId { get; set; }
        public int RelatedUserApplicationId { get; private set; }
        public UserApplication UserApplication { get; set; }
        public UserRelationType UserRelationType { get; private set; }
    }
}
