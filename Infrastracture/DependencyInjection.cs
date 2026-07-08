using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SwimGo.Core.Repositories.Base;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Repositories;
using SwimGo.Infrastructure.Repositories.Base;
using System.Configuration;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.UnitOfWorks;
using SwimGo.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using SwimGo.Core.Global;
using SwimGo.Core.Repositories;
using SwimGo.Core.Notifications;
using SwimGo.Infrastructure.Notifications;
using SwimGo.Infrastructure.DataConfiguration;
using SwimGo.Infrastructure.ModelConfiguration;
using SwimGo.Core;
using SwimGo.Core.Entities;

namespace SwimGo.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAuthInfrastructureDependencyInjection(this IServiceCollection services, AppSettingsConfiguration settings)
        {

            // For ERP Identity
            services.AddDbContext<SwimGoContext>(
                m => m.UseSqlServer(settings.ConnectionStrings.SwimGoDB));

            services.AddIdentity<ApplicationUser, ApplicationRole>(o =>
            {
                o.User.RequireUniqueEmail = false;
            })
                .AddEntityFrameworkStores<SwimGoContext>()
                //.AddUserManager<ApplicationUserManager>()
                .AddDefaultTokenProviders();

            // Overwrite the default password complixity
            services.Configure<IdentityOptions>(option => {
                option.Password.RequiredLength = 6;
                option.Password.RequireUppercase = false;
                option.Password.RequireLowercase = false;
                option.Password.RequireDigit = false;
                option.Password.RequireNonAlphanumeric = false;
                option.User.RequireUniqueEmail = false;
            }
            );

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IPermissionRepository), typeof(PermissionRepository));

            services.AddScoped(typeof(IRolePermissionRepository<RolePermission>), typeof(RolePermissionRepository));
            services.AddScoped(typeof(IUserRoleRepository<IdentityUserRole<string>>), typeof(UserRoleRepository));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ApplicationUserManager>();
            services.AddScoped<GlobalInfo>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<INotification, NotificationContext>();

            services.AddScoped<IClubRepository, ClubRepository>();
            services.AddScoped<ICoachRepository, CoachRepository>();
            services.AddScoped<ICoachCardRepository, CoachCardRepository>();
            services.AddScoped<IRentLaneRepository, RentLaneRepository>();
            services.AddScoped<IPlayerRepository, PlayerRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IConversationRepository, ConversationRepository>();


            services.AddScoped(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
            services.AddScoped<PermissionConfiguration>();
            services.AddScoped<RoleConfiguration>();
            services.AddScoped<RolePermissionConfiguration>();
            services.AddScoped<UserConfiguration>();
            services.AddScoped<UserRolesConfiguration>();
            services.AddScoped<CourseTypeConfiguration>();

            services.AddScoped<ApplicationUserMapping>();
            services.AddScoped<ApplicationRoleMapping>();
            services.AddScoped<IdentityUserRoleMapping>();
            services.AddScoped<IdentityUserClaimMapping>();
            services.AddScoped<IdentityUserLoginMapping>();
            services.AddScoped<IdentityRoleClaimMapping>();
            services.AddScoped<IdentityUserTokenMapping>();
            
            return services;
        }
    }
}
