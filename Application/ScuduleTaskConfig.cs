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
            RecurringJob.AddOrUpdate(
                  "UpdateSessionsAttendance",
                   () =>
                      serviceProvider.CreateScope().ServiceProvider.GetRequiredService<IHangFireService>().UpdateSessionsAttendance(),
                  "0 0 * * *",
                        new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.Utc
                        });

            RecurringJob.AddOrUpdate(
                  "UpdateCoursesEndDate",
                   () =>
                      serviceProvider.CreateScope().ServiceProvider.GetRequiredService<IHangFireService>().UpdateCoursesEndDate(),
                  "0 1 * * *",
                        new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.Utc
                        });

        }
    }

}
