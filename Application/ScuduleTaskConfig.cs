using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using SwimGo.Application;
using SwimGo.Application.Services;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;

namespace SwimGo.Application
{
    public static class JobSchedulerConfig
    {
        public static void ConfigureRecurringJobs(IServiceProvider serviceProvider)
        {
            //RecurringJob.AddOrUpdate(
            //      "UpcomingBookingRemindPlayers",
            //       () =>
            //          serviceProvider.CreateScope().ServiceProvider.GetRequiredService<IHangFireService>().UpcomingBookingRemindPlayers(),
            //      "0 5 * * *",
            //            new RecurringJobOptions
            //            {
            //                TimeZone = TimeZoneInfo.Utc
            //            });

        }
    }

}
