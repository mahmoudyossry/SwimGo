using AutoMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimGo.Application.Dto;
using SwimGo.Application.Mapper;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base; 
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Helper;
using SwimGo.Core.IDto;
using SwimGo.Core.Notifications;
using SwimGo.Core.Repositories;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastracture.Migrations;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.Web;

namespace SwimGo.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public DashboardService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , IUserRoleRepository<IdentityUserRole<string>> userRole
            , GlobalInfo globalInfo
            , IPasswordHasher<ApplicationUser> passwordHasher
            , AppSettingsConfiguration appSettings
            )
        {
            this.userManager = userManager;
            this.mapper = mapper;
            this.roleManager = roleManager;
            this.unitOfWork = unitOfWork;
            this.userRole = userRole;
            this.globalInfo = globalInfo;
            this.passwordHasher = passwordHasher;
            this.appSettings = appSettings;
        }
        public async Task<List<SubscriptionMonthCountDto>> GetLast3MonthsCount(long clubId)
        {
            return await unitOfWork.Subscription.GetLast3MonthsCount(clubId);
        }
        public async Task<List<SubscriptionLevelDto>> GetGroupedByLevel(DashboardInputDto inputDto)
        {
            return await unitOfWork.Subscription.GetGroupedByLevel(inputDto);
        }
        public async Task<AttendanceRateDto> GetAttendanceRate(DashboardInputDto inputDto)
        {
            return await unitOfWork.Subscription.GetAttendanceRate(inputDto);
        }
        public async Task<List<TopCoachRevenueDto>> GetTopRevenueCoaches(DashboardInputDto inputDto)
        {
            return await unitOfWork.Subscription.GetTopRevenueCoaches(inputDto);
        }
        public async Task<RevenueSummaryDto> GetRevenueBlocks(DashboardInputDto inputDto)
        {
            return await unitOfWork.Subscription.GetRevenueSummary(inputDto);
        }
    }
}
