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
using SwimGo.Core.Repositories.Base;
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
    public class CourseService : BaseService<Course, CourseDto, CourseDto>, ICourseService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;
        private readonly INotificationService notificationService;

        public CourseService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , IUserRoleRepository<IdentityUserRole<string>> userRole
            , GlobalInfo globalInfo
            , IPasswordHasher<ApplicationUser> passwordHasher
            , AppSettingsConfiguration appSettings
            , INotificationService notificationService
            ) : base(unitOfWork, mapper)
        {
            this.userManager = userManager;
            this.mapper = mapper;
            this.roleManager = roleManager;
            this.unitOfWork = unitOfWork;
            this.userRole = userRole;
            this.globalInfo = globalInfo;
            this.passwordHasher = passwordHasher;
            this.appSettings = appSettings;
            this.notificationService = notificationService;
        }
        public async Task<PagingResultDto<CourseDto>> GetAll(CoursePagingInputDto pagingInputDto)
        {
            var result = await unitOfWork.Course.GetAllAsync(pagingInputDto);

            var list = mapper.Map<IList<CourseDto>>(result.Items);

            var response = new PagingResultDto<CourseDto>
            {
                Result = list,
                Total = result.TotalCount
            };

            return response;
        }
        public async Task<PoolMapResultDto> GetAllForPoolMap(PoolMapPagingInputDto pagingInputDto)
        {
            var result = await unitOfWork.Course.GetAllForPoolMap(pagingInputDto);
            var rentLanes = await unitOfWork.RentLane.GetAllForPoolMap(pagingInputDto.CoachId, pagingInputDto.CourseDateTime);
            var list = mapper.Map<List<CourseDto>>(result.Items);
            var rentLaneList = mapper.Map<List<RentLaneDto>>(rentLanes);
            if (!pagingInputDto.IsCoachView)
            {
                foreach (var course in list)
                {
                    var courseSchedule = result.Items.FirstOrDefault(x => x.Id == course.Id)?
                        .CourseSchedule.FirstOrDefault(x => x.DayOfWeek == (int)pagingInputDto.CourseDateTime.DayOfWeek);

                    course.CurrentLaneNumber = courseSchedule?.LaneId ?? 0;
                }
            }
            var response = new PoolMapResultDto
            {
                Courses = list,
                RentLanes = rentLaneList
            };

            return response;
        }
        public override async Task<CourseDto> GetById(long id)
        {
            var entity = await unitOfWork.Course.GetWithChildrenAsync(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<CourseDto>(entity);
            return response;
        }

        public async Task<CourseDto> GetWithActiveSubscriptions(long id, DateTime courseDateTime)
        {
            var entity = await unitOfWork.Course.GetWithActiveSubscriptions(id, courseDateTime);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<CourseDto>(entity);
            return response;
        }

        public override async Task<CourseDto> Create(CourseDto input)
        {
            if (!globalInfo.AssignedClubs.Contains(input.ClubId) && globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin)
                throw new AppException(ExceptionEnum.NotAuthorized);

            ValidateCreateNewCourse(input);
            var entity = await base.Create(input);
            await unitOfWork.CompleteAsync();
            return entity;
        }

        public void ValidateCreateNewCourse(CourseDto input)
        {
            if (input.StartDate < DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime()))
                throw new AppException(ExceptionEnum.InvalidSlotDate);
            if (input.SessionCount > 0 && input.EndDate < input.StartDate)
                throw new AppException(ExceptionEnum.InvalidSlotDate);
            if (input.SessionCount <= 0)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            if (input.MinAllowedSessionCount < 1 || input.MaxPlayersPerSlot < 1)
                throw new AppException(ExceptionEnum.ModelNotValid);
            if (input.CoursePricePlan.Count() < 1)
                throw new AppException(ExceptionEnum.ModelNotValid);
            if (input.CoursePricePlan.Count(x => x.IsDefaultPlan) != 1 && !input.CalcBestPrice)
                throw new AppException(ExceptionEnum.CoursePricePlanNotFound);
        }

        public override async Task<CourseDto> Update(CourseDto input)
        {
            if (!globalInfo.AssignedClubs.Contains(input.ClubId) && globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin)
                throw new AppException(ExceptionEnum.NotAuthorized);

            if (input.StartDate < DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime()))
                throw new AppException(ExceptionEnum.InvalidSlotDate);
            if (input.SessionCount > 0 && input.EndDate < input.StartDate)
                throw new AppException(ExceptionEnum.InvalidSlotDate);
            if (input.SessionCount <= 0)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            if (input.MinAllowedSessionCount < 1 || input.MaxPlayersPerSlot < 1)
                throw new AppException(ExceptionEnum.ModelNotValid);
            if (input.CoursePricePlan.Count() < 1)
                throw new AppException(ExceptionEnum.ModelNotValid);
            if (input.CoursePricePlan.Count(x => x.IsDefaultPlan) != 1)
                throw new AppException(ExceptionEnum.CoursePricePlanNotFound);
            var entity = await unitOfWork.Course.GetWithChildrenAsync(input.Id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            mapper.Map(input, entity, typeof(CourseDto), typeof(Course));

            await unitOfWork.CompleteAsync();
            return input;
        }
        public async Task<CourseDto> RentLane(CourseDto input)
        {
            if (!globalInfo.AssignedClubs.Contains(input.ClubId) && globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin)
                throw new AppException(ExceptionEnum.NotAuthorized);

            if (input.StartDate < DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime()))
                throw new AppException(ExceptionEnum.InvalidSlotDate);
            if (input.SessionCount > 0 && input.EndDate < input.StartDate)
                throw new AppException(ExceptionEnum.InvalidSlotDate);
            if (input.SessionCount <= 0)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            if (input.MinAllowedSessionCount < 1 || input.MaxPlayersPerSlot < 1)
                throw new AppException(ExceptionEnum.ModelNotValid);
            if (input.CoursePricePlan.Count() < 1)
                throw new AppException(ExceptionEnum.ModelNotValid);
            var entity = await base.Create(input);
            await unitOfWork.CompleteAsync();
            return entity;
        }
        public async Task<List<LaneCapacityDto>> GetReservedCapacity(long clubId, DateTime? courseStartDate, DayOfWeek day, TimeSpan slotFrom, TimeSpan slotTo)
        {
            if (courseStartDate == null)
                courseStartDate = EgyptDateTime.GetCurrentEgDateTime();
            return await unitOfWork.Course.GetReservedCapacity(clubId, courseStartDate.Value.Date, day, slotFrom, slotTo);
        }
        public async Task NotifyAllInCourse(long courseId, string title, string body, string route)
        {
            var courseDateTime = EgyptDateTime.GetCurrentEgDateTime();
            var entity = await unitOfWork.Player.GetAllActiveInCourse(courseId);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            foreach (var player in entity)
            {
                if (player.UserId != null)
                {
                    notificationService.QueuePushNotification(player.UserId, player.User.DeviceToken, title, body, route);
                    if(player.ParentId != null && player.Parent.UserId != null)
                        notificationService.QueuePushNotification(player.Parent.UserId, player.Parent.User.DeviceToken, title, body, route);
                }
            }
        }
        override public async Task Delete(long id)
        {
            var entity = await unitOfWork.Course.GetWithChildrenAsync(id);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            if (entity.Subscriptions.Any(x => x.EndDate > DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime())))
                throw new AppException(ExceptionEnum.OverlappingSubscription);
            await base.Delete(id);
            await unitOfWork.CompleteAsync();
        }
    }
}
