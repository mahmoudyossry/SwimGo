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
    public class ClubService : BaseService<Club, ClubDto, ClubDto>, IClubService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public ClubService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , IUserRoleRepository<IdentityUserRole<string>> userRole
            , GlobalInfo globalInfo
            ,IPasswordHasher<ApplicationUser> passwordHasher
            ,AppSettingsConfiguration appSettings
            ):base(unitOfWork,mapper)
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
        public override async Task<ClubDto> GetById(long id)
        {
           var entity = await unitOfWork.Club.GetWithChildren(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<ClubDto>(entity);
            return response;
        }

        public override async Task<ClubDto> Create(ClubDto input)
        {
            if (input.WorkingTo <= input.WorkingFrom || (input.WorkingTo - input.WorkingFrom).Days > 1)
                throw new AppException(ExceptionEnum.InvalidWorkingHours);
            
            var club=await base.Create(input);
            await unitOfWork.CompleteAsync();
            return club;
        }
        public override async Task<ClubDto> Update(ClubDto input)
        {
            if (input.WorkingTo <= input.WorkingFrom || (input.WorkingTo - input.WorkingFrom).Days > 1)
                throw new AppException(ExceptionEnum.InvalidWorkingHours);

            var entity = await unitOfWork.Club.GetWithChildren(input.Id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            // detect new days off
            var existingDaysOff = entity.ClubDaysoff ?? new List<ClubDayoff>();
            var newDaysOff = input.ClubDaysoff ?? new List<ClubDayoff>();
            var addedDays = newDaysOff
                                .Where(x => !existingDaysOff.Any(e =>
                                    e.IsWeekly == x.IsWeekly &&
                                    e.DayOfWeek == x.DayOfWeek &&
                                    e.Date.Value.Date == x.Date.Value.Date))
                                .ToList();

            foreach (var day in addedDays)
            {
                var hasSessions = await IsDateHasSessions(entity.Id, day.Date.Value, day.IsWeekly);

                if (hasSessions)
                    throw new AppException(ExceptionEnum.DayAlreadyHasSessions);
            }

            mapper.Map(input, entity, typeof(ClubDto), typeof(Club));

            await unitOfWork.CompleteAsync();
            return input;
        }
        public  async Task<bool> IsDateHasSessions(long clubId ,DateTime date ,bool isWeekly)
        {
            if(globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type!= UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Any(x=>x == clubId))
                throw new AppException(ExceptionEnum.NotAuthorized);

            var entity = await unitOfWork.SubscriptionSession.AsQueryable().AsNoTracking()
                .Where(x=>isWeekly ? x.DayOfWeek == (int)date.DayOfWeek : x.SessionDate == date.Date)
                .Where(x => x.Subscription.Course.ClubId == clubId && x.AttendanceStatus == Core.Global.Enum.AttendanceStatusEnum.Upcoming)
                .FirstOrDefaultAsync();

            if (entity == null)
                return false;

            return true;
        }
    }
}
