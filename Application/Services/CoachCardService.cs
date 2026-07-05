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
using System.Numerics;
using System.Threading.Tasks;
using System.Web;

namespace SwimGo.Application.Services
{
    public class CoachCardService : BaseService<CoachCard, CoachCardDto, CoachCardDto>, ICoachCardService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public CoachCardService(ApplicationUserManager userManager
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
        public override async Task<CoachCardDto> GetById(long id)
        {
           var entity = await unitOfWork.CoachCard.GetWithChildrenAsync(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<CoachCardDto>(entity);
            return response;
        }

        public override async Task<CoachCardDto> Create(CoachCardDto input)
        {
            if(globalInfo.Type!=UserTypeEnum.Admin&&globalInfo.Type!=UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Contains(input.ClubId))
                throw new AppException(ExceptionEnum.ClubRequired);
            if (input.EndDate < input.StartDate)
                throw new AppException(ExceptionEnum.InvalidSubcriptionDate);
            if (input.StartDate < DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime()))
                throw new AppException(ExceptionEnum.InvalidSubcriptionDate);
            if (input.TotalSessions < 1)
                throw new AppException(ExceptionEnum.InvalidSlotDuration);
            if (input.Total != input.Paid + input.Remaining + input.Discount)
                throw new AppException(ExceptionEnum.InvalidAmount);
            if (input.Payments.Sum(x => x.Amount) != input.Paid)
                throw new AppException(ExceptionEnum.InvalidPaidAmount);
            if (input.Discount < 0 || input.Discount > input.Total)
                throw new AppException(ExceptionEnum.InvalidDiscount);
            input.CourseTypeId =(int) CourseTypeEnum.CoachCards;
            foreach (var item in input.Payments)
            {
                item.ClubId = input.ClubId;
            }
            var club=await base.Create(input);
            await unitOfWork.CompleteAsync();
            return club;
        }
        public  async Task TakeCardAttendance(long cardId , int sessionCount)
        {   
           if(sessionCount <= 0)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            var card = await unitOfWork.CoachCard.GetWithChildrenAsync(cardId);
            if (card == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            if (card.RemainingSessions < sessionCount)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            card.RemainingSessions -= sessionCount;
            if(card.CoachCardAttendances == null)
                card.CoachCardAttendances = new List<CoachCardAttendance>();
            card.CoachCardAttendances.Add(new CoachCardAttendance() { UsingSessionCount = sessionCount });
            await unitOfWork.CompleteAsync();
        }
    }
}
