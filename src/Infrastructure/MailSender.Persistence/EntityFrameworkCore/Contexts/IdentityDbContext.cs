using MailSender.Application.Interfaces.DataAccess.Contexts;
using MailSender.Application.Interfaces.Models;
using MailSender.Domain.Common;
using MailSender.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace MailSender.Persistence.EntityFrameworkCore.Contexts
{
    public class IdentityDbContext : DbContext, IIdentityDbContext
    {
        private readonly IIdentityUser _identityUser;
        public IdentityDbContext(DbContextOptions<IdentityDbContext> dbContextOptions, IIdentityUser identityUser) : base(dbContextOptions) 
        {
            _identityUser = identityUser;
        }

        public DbSet<Claim> Claims { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RoleClaim> RoleClaims { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserApplication> UserApplications { get; set; }
        public DbSet<UserCompany> UserCompanies { get; set; }
        public DbSet<UserRelation> UserRelations { get; set; }
        public DbSet<UserRelationType> UserRelationTypes { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserStatusType> UserStatusTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var identityCxAssembly = typeof(IdentityDbContext).Assembly;
            builder.ApplyConfigurationsFromAssembly(identityCxAssembly, x => x.Namespace == "MailSender.Persistence.EntityFrameworkCore.Configration.IdentityConfiguration");
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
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

            return await base.SaveChangesAsync();
        }

    }
}
