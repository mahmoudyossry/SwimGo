using SwimGo.Core.Entities;
using SwimGo.Core.UnitOfWork;
using SwimGo.Application.Services;
using SwimGo.Application.Dto;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Global;
using Microsoft.AspNetCore.Hosting;
using SwimGo.Core.IDto;
using SwimGo.Core.Entities.Base;
using System.Globalization;

namespace SwimGo.Application.Services
{
    public class HangFireService : IHangFireService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly IEmailService emailService;
        private readonly INotificationService notificationService;
        private readonly IHostingEnvironment hostingEnvironment;

        public HangFireService(IUnitOfWork unitOfWork
            , GlobalInfo globalInfo
            ,IEmailService emailService
            ,INotificationService notificationService
            , Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment
            ) 
        {
            this.unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.emailService = emailService;
            this.notificationService = notificationService;
            this.hostingEnvironment = hostingEnvironment;
        }

    }
}
