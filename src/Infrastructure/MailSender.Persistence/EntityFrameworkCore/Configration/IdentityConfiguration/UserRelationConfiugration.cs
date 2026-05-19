using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration
{
    public class UserRelationConfiugration : IEntityTypeConfiguration<UserRelation>
    {
        public void Configure(EntityTypeBuilder<UserRelation> builder)
        {
            builder.Property(x => x.RelatedUserApplicationId).IsRequired();
            builder.HasOne(x => x.UserApplication);
            builder.HasOne(x => x.UserRelationType);
        }
    }
}
