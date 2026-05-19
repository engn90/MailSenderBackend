using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Application.Interfaces.Models;
using MailSender.Domain.Common;
using MailSender.Domain.Entities.MailSender;
using Microsoft.EntityFrameworkCore;

namespace MailSender.Persistence.EntityFrameworkCore.Contexts
{
    public class EFMailSenderDbContext : DbContext, IMailSenderDbContext
    {
        private readonly IIdentityUser _identityUser;
        public EFMailSenderDbContext(DbContextOptions<EFMailSenderDbContext> dbContextOptions, IIdentityUser identityUser) : base(dbContextOptions) 
        {
            _identityUser = identityUser;
        }

        public DbSet<Domain.Entities.MailSender.Attribute> Attributes { get; set; }
        public DbSet<MappedColumns> MappedColumns { get; set; }
        public DbSet<MessageGroup> MessageGroups { get; set; }
        public DbSet<MessageGroupTemplate> MessageGroupTemplates { get; set; }
        public DbSet<MessageSend> MessageSends { get; set; }
        public DbSet<MessageSendDetail> MessageSendDetails { get; set; }
        public DbSet<MessageSendDetailContent> MessageSendDetailContents { get; set; }
        public DbSet<MessageSendDetailStatus> MessageSendDetailStatus { get; set; }
        public DbSet<MessageSendStatus> MessageSendStatus { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<TemplateAttribute> TemplateAttributes { get; set; }
        public DbSet<TemplateType> TemplateTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var mailSenderCxAssemb = typeof(EFMailSenderDbContext).Assembly;
            builder.ApplyConfigurationsFromAssembly(mailSenderCxAssemb, x => x.Namespace == "MailSender.Persistence.EntityFrameworkCore.Configration.MailSenderConfiguration");
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken=default)
        {
            var entries = ChangeTracker.Entries<AuditableEntity>().Where(e => (e.State == EntityState.Added || e.State == EntityState.Modified)).ToList();
            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        entry.Entity.CreatedBy = _identityUser?.UserId ?? 0;
                        break;

                    case EntityState.Modified:
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        entry.Entity.LastModifiedBy = _identityUser?.UserId ?? 0;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
