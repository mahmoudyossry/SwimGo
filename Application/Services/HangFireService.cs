using System.Globalization;
using Microsoft.AspNetCore.Hosting;
using SwimGo.Application.Dto;
using SwimGo.Application.Services;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Helper;
using SwimGo.Core.IDto;
using SwimGo.Core.UnitOfWork;

namespace SwimGo.Application.Services
{
    public class HangFireService : IHangFireService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly IEmailService emailService;
        private readonly IHostingEnvironment hostingEnvironment;

        public HangFireService(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IEmailService emailService,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment
        )
        {
            this.unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.emailService = emailService;
            this.hostingEnvironment = hostingEnvironment;
        }

        public async Task UpdateSessionsAttendance()
        {
            try
            {
                 await unitOfWork.Subscription.GetSessionsForUpdateAttendance(
                    EgyptDateTime.GetCurrentEgDateTime().Date
                );
            }
            catch (Exception ex)
            {
                await emailService.SendEmailAsync(
                    "myossry97@gmail.com",
                    "SwimGo HangFireService.UpdateSessionsAttendance",
                    $"An error occurred while updating sessions attendance: {ex.Message}"
                );
            }
        }

        public async Task UpdateCoursesEndDate()
        {
            try
            {
                while (true)
                {
                    var courses = await unitOfWork.Course.GetCoursesForUpdateEndDate(
                        EgyptDateTime.GetCurrentEgDateTime().Date , 100
                    );
                    if (!courses.Any())
                        break;
                    foreach (var course in courses)
                    {
                        if (course.AutoRenewSessionBased)
                        {
                            course.StartDate = new DateOnly(
                                course.StartDate.Year,
                                course.StartDate.Month,
                                1
                            ).AddMonths(1);
                            int remainingSessions = course.SessionCount.Value;

                            var selectedDays = course
                                .CourseSchedule.Select(x => (DayOfWeek)x.DayOfWeek)
                                .Distinct()
                                .ToList();

                            var currentDate = course.StartDate;

                            while (remainingSessions > 0)
                            {
                                if (selectedDays.Contains(currentDate.DayOfWeek))
                                {
                                    remainingSessions--;

                                    if (remainingSessions == 0)
                                    {
                                        course.EndDate = currentDate;
                                        break;
                                    }
                                }

                                currentDate = currentDate.AddDays(1);
                            }
                        }
                        else
                        {
                            course.StartDate = new DateOnly(
                                course.StartDate.Year,
                                course.StartDate.Month,
                                1
                            ).AddMonths(1);
                            course.EndDate = course.StartDate.AddMonths(1).AddDays(-1);
                            var selectedDays = course
                                .CourseSchedule.Select(x => (DayOfWeek)x.DayOfWeek)
                                .Distinct()
                                .ToList();

                            int sessionCount = 0;

                            for (
                                var date = course.StartDate;
                                date <= course.EndDate;
                                date = date.AddDays(1)
                            )
                            {
                                if (selectedDays.Contains(date.DayOfWeek))
                                {
                                    sessionCount++;
                                }
                            }

                            course.SessionCount = sessionCount;
                        }
                    }
                    await unitOfWork.CompleteAsync();
                }
            }
            catch (Exception ex)
            {
                await emailService.SendEmailAsync(
                    "myossry97@gmail.com",
                    "SwimGo HangFireService.UpdateCoursesEndDate",
                    $"An error occurred while updating courses end date: {ex.Message}"
                );
            }
        }
    }
}
