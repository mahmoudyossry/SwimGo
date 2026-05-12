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
using System.Globalization;

namespace SwimGo.Application.Services
{
    public class HangFireService : IHangFireService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly IEmailService emailService;
        private readonly IHostingEnvironment hostingEnvironment;

        public HangFireService(IUnitOfWork unitOfWork
            , GlobalInfo globalInfo
            , IEmailService emailService
            , Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment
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
                var sessions = await unitOfWork.Subscription.GetSessionsForUpdateAttendance(EgyptDateTime.GetCurrentEgDateTime().Date);
                foreach (var session in sessions)
                {
                    session.AttendanceStatus = AttendanceStatusEnum.Absent;
                    session.Note = "System marked as absent";
                }
                await unitOfWork.CompleteAsync();
            }
            catch (Exception ex)
            {
               await emailService.SendEmailAsync("myossry97@gmail.com", "SwimGo HangFireService.UpdateSessionsAttendance", $"An error occurred while updating sessions attendance: {ex.Message}");
            }

        }
    }
}
