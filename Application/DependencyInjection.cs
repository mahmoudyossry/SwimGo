using Microsoft.Extensions.DependencyInjection;
using SwimGo.Application;
using SwimGo.Application.Mapper;
using SwimGo.Application.Services;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Notifications;
using SwimGo.Infrastructure.Notifications;

namespace SwimGo.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAuthApplicationDependencyInjection(this IServiceCollection services, AppSettingsConfiguration config)
        {
            services.AddSingleton(config);
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IAuthenticateService, AuthenticateService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ILookupService, LookupService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IHangFireService, HangFireService>();

            services.AddScoped<IClubService, ClubService>();
            services.AddScoped<ICoachService, CoachService>();
            services.AddScoped<ICoachCardService, CoachCardService>();
            services.AddScoped<IRentLaneService, RentLaneService>();
            services.AddScoped<IPlayerService, PlayerService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IConversationService, ConversationService>();

            services.AddScoped(typeof(IService<,,>), typeof(BaseService<,,>));
            services.AddScoped(typeof(IFileService), typeof(FileService));
            //services.AddSingleton(typeof(AppSettingsConfiguration));

            return services;
        }
    }
}
