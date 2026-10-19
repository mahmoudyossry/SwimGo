using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Authorization;
using SwimGo.Core.Entities.Base;
using SwimGo.Infrastructure.DataConfiguration;
using SwimGo.Core.Global;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.ModelConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SwimGo.Core.Helper;
using System.Reflection.Emit;

namespace SwimGo.Infrastructure.Data
{
    public class SwimGoContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        private readonly GlobalInfo globalInfo;
        private readonly ApplicationUserMapping applicationUserMapping;
        private readonly ApplicationRoleMapping applicationRoleMapping;
        private readonly IdentityUserRoleMapping identityUserRoleMapping;
        private readonly IdentityUserClaimMapping identityUserClaimMapping;
        private readonly IdentityUserLoginMapping identityUserLoginMapping;
        private readonly IdentityRoleClaimMapping identityRoleClaimMapping;
        private readonly IdentityUserTokenMapping identityUserTokenMapping;

        private readonly UserRolesConfiguration userRolesConfiguration;
        private readonly PermissionConfiguration permissionConfiguration;
        private readonly RoleConfiguration roleConfiguration;
        private readonly RolePermissionConfiguration rolePermissionConfiguration;
        private readonly UserConfiguration userConfiguration;
        private readonly CourseTypeConfiguration courseTypeConfiguration;

        public SwimGoContext(DbContextOptions<SwimGoContext> options
                        , GlobalInfo globalInfo
                        , ApplicationUserMapping applicationUserMapping
                        , ApplicationRoleMapping applicationRoleMapping
                        , IdentityUserRoleMapping identityUserRoleMapping
                        , IdentityUserClaimMapping identityUserClaimMapping
                        , IdentityUserLoginMapping identityUserLoginMapping
                        , IdentityRoleClaimMapping identityRoleClaimMapping
                        , IdentityUserTokenMapping identityUserTokenMapping

                        , UserRolesConfiguration userRolesConfiguration
                        , RolePermissionConfiguration rolePermissionConfiguration
                        , RoleConfiguration roleConfiguration
                        , PermissionConfiguration permissionConfiguration
                        , UserConfiguration userConfiguration
                        , CourseTypeConfiguration courseTypeConfiguration
            ) : base(options)
        {
            this.globalInfo = globalInfo;
            this.applicationUserMapping = applicationUserMapping;
            this.applicationRoleMapping = applicationRoleMapping;
            this.identityUserRoleMapping = identityUserRoleMapping;
            this.identityUserClaimMapping = identityUserClaimMapping;
            this.identityUserLoginMapping = identityUserLoginMapping;
            this.identityRoleClaimMapping = identityRoleClaimMapping;
            this.identityUserTokenMapping = identityUserTokenMapping;

            this.userRolesConfiguration = userRolesConfiguration;
            this.permissionConfiguration = permissionConfiguration;
            this.roleConfiguration = roleConfiguration;
            this.rolePermissionConfiguration = rolePermissionConfiguration;
            this.userConfiguration = userConfiguration;
            this.courseTypeConfiguration = courseTypeConfiguration;
        }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Club> Clubs { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<SubscriptionSession> SubscriptionSessions { get; set; }
        public DbSet<Level> Level { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<UserClub>()
                .HasOne(uc => (ApplicationUser)uc.User) 
                .WithMany(u => u.UserClubs)
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Player>()
               .HasOne(e => (ApplicationUser)e.User)
               .WithOne()
               .HasForeignKey<Player>(e => e.UserId);

            builder.Entity<Parent>()
               .HasOne(e => (ApplicationUser)e.User)
               .WithOne()
               .HasForeignKey<Parent>(e => e.UserId);

            builder.Entity<UserClub>()
                .HasOne(uc => uc.Club)
                .WithMany(c => c.UserClubs)
                .HasForeignKey(uc => uc.ClubId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SubscriptionSession>()
                .HasOne(uc => (ApplicationUser)uc.AttendanceBy)
                .WithMany(c => c.AttendanceSessions)
                .HasForeignKey(uc => uc.AttendanceById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Conversation>()
                .HasOne(uc => (ApplicationUser)uc.SenderUser)
                .WithMany(c => c.Conversations)
                .HasForeignKey(uc => uc.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ConversationMessage>()
                .HasOne(uc => (ApplicationUser)uc.SenderUser)
                .WithMany(c => c.ConversationMessages)
                .HasForeignKey(uc => uc.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SubscriptionSession>().HasIndex(x => x.SessionDate);
            builder.Entity<Subscription>().HasIndex(x => x.StartDate);
            builder.Entity<Course>().HasIndex(x => x.StartDate);
            //builder.Entity<Player>()
            //   .HasOne(e => (ApplicationUser)e.AppUser)
            //   .WithOne()
            //   .HasForeignKey<Player>(e => e.Id);

            base.OnModelCreating(builder);
            SetGlobalFilters(builder);
            ApplyModelMapping(builder);
            ApplyConfigurations(builder);
        }
        private void ApplyModelMapping(ModelBuilder builder)
        {
            builder.ApplyConfiguration(applicationUserMapping);
            builder.ApplyConfiguration(applicationRoleMapping);
            builder.ApplyConfiguration(identityUserRoleMapping);
            builder.ApplyConfiguration(identityUserClaimMapping);
            builder.ApplyConfiguration(identityUserLoginMapping);
            builder.ApplyConfiguration(identityRoleClaimMapping);
            builder.ApplyConfiguration(identityUserTokenMapping);
        }

        #region SaveChanges 
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            BeforeSaveProccess();

            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            BeforeSaveProccess();

            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            BeforeSaveProccess();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        #endregion
        private void ApplyConfigurations(ModelBuilder builder)
        {
            builder.ApplyConfiguration(permissionConfiguration);
            builder.ApplyConfiguration(userConfiguration);
            builder.ApplyConfiguration(userRolesConfiguration);
            builder.ApplyConfiguration(roleConfiguration);
            builder.ApplyConfiguration(rolePermissionConfiguration);
            builder.ApplyConfiguration(courseTypeConfiguration);
        }

        private void SetGlobalFilters(ModelBuilder builder)
        {
            builder.SetQueryFilterOnAllEntities<ISoftDelete>(p => !p.IsDeleted);
        }

        private void BeforeSaveProccess()
        {
            var changes = from e in this.ChangeTracker.Entries()
                          where e.State != EntityState.Unchanged
                          select e;

            foreach (var change in changes)
            {
                if (change.State == EntityState.Added)
                {
                    //if (change.Entity.GetType() == typeof(IAuditEntityx<>))
                    if (change.Entity is IAudit)
                    {
                        ((IAudit)change.Entity).CreateUser = globalInfo.UserId;
                        ((IAudit)change.Entity).CreateUserName = globalInfo.UserName;
                        ((IAudit)change.Entity).CreateDate = EgyptDateTime.GetCurrentEgDateTime();
                    }
                }
            }
        }
    }
}
