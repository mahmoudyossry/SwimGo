using AutoMapper;
using Google.Api.Gax;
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
    public class SubscriptionService : BaseService<Subscription, SubscriptionDto, SubscriptionDto>, ISubscriptionService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public SubscriptionService(ApplicationUserManager userManager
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
        public async Task<PagingResultDto<SubscriptionDto>> GetAll(SubscriptionPagingInputDto pagingInputDto)
        {
            var result = await unitOfWork.Subscription.GetAllAsync(pagingInputDto);

            var list = mapper.Map<IList<SubscriptionDto>>(result.Items);

            var response = new PagingResultDto<SubscriptionDto>
            {
                Result = list,
                Total = result.TotalCount
            };

            return response;
        }
        public override async Task<SubscriptionDto> GetById(long id)
        {
           var entity = await unitOfWork.Subscription.GetWithChildrenAsync(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<SubscriptionDto>(entity);
            return response;
        }

        public override async Task<SubscriptionDto> Create(SubscriptionDto input)
        {
            await ValidateSubscription(input);

            var entity = await base.Create(input);
            await unitOfWork.CompleteAsync();
            return entity;
        }

        public async Task ValidateSubscription(SubscriptionDto input)
        {
            if (input.EndDate.Date < input.StartDate.Date)
                throw new AppException(ExceptionEnum.InvalidSubcriptionDate);
            if (input.StartDate.Date < EgyptDateTime.GetCurrentEgDateTime().Date)
                throw new AppException(ExceptionEnum.InvalidSubcriptionDate);
            if (input.TotalSessions < 1)
                throw new AppException(ExceptionEnum.InvalidSlotDuration);
            if (input.Total != input.Paid + input.Remaining + input.Discount)
                throw new AppException(ExceptionEnum.InvalidAmount);
            if (input.SubscriptionSchedule.Count() < 1 || input.SubscriptionSessions.Count() < 1)
                throw new AppException(ExceptionEnum.SubscriptionScheduleRequired);
            if(input.Payments.Sum(x => x.Amount) != input.Paid)
                throw new AppException(ExceptionEnum.InvalidPaidAmount);

            var course = await unitOfWork.Course.GetWithChildrenForValidationAsync(input.CourseId);
            input.ClubId = course.ClubId;
            var total=CalculateSubscriptionTotal(input.TotalSessions, course.CoursePricePlan.ToList(),course.CalcBestPrice);
            if(total != input.Total - input.Discount)
                throw new AppException(ExceptionEnum.InvalidTotalAmount);
            ValidateSubscriptionSessions(input, course);
        }
        public async Task<List<SubscriptionSessionDto>> GenerateSessions(SubscriptionDto subscription)
        {
            var sessions = new List<SubscriptionSessionDto>();
            var remainingSessions = subscription.TotalSessions;
            var course = await unitOfWork.Course.GetWithChildrenForValidationAsync(subscription.CourseId);
            foreach (var schedule in subscription.SubscriptionSchedule)
            {
                var valid = course.CourseSchedule.Any(x =>
                    x.DayOfWeek == schedule.DayOfWeek &&
                    schedule.StartTime >= x.StartTime &&
                    schedule.EndTime <= x.EndTime);

                if (!valid)
                    throw new AppException(ExceptionEnum.InvalidSubscriptionSchedule);
            }
            if (course == null)
                throw new AppException(ExceptionEnum.CourseNotExist);
            for (var date = subscription.StartDate.Date;
                 date <= subscription.EndDate.Date && remainingSessions > 0;
                 date = date.AddDays(1))
            {
                var day = (int)date.DayOfWeek;

                var daySchedules = subscription.SubscriptionSchedule
                    .Where(x => x.DayOfWeek == day)
                    .ToList();

                if (!daySchedules.Any())
                    continue;

                // Club DayOff
                var clubClosed = course.Club.ClubDaysoff.Any(x =>
                    (x.Date != null && x.Date.Value.Date == date) ||
                    (x.IsWeekly && (int)x.DayOfWeek == day));
                if (clubClosed)
                    continue;

                // Course DayOff
                var courseClosed = course.CourseDaysOff.Any(x => x.Date.Date == date);
                if (courseClosed)
                    continue;

                foreach (var schedule in daySchedules)
                {
                    var hours = (int)(schedule.EndTime - schedule.StartTime).TotalHours;

                    if (hours <= 0)
                        throw new AppException(ExceptionEnum.InvalidSessionTime);

                    sessions.Add(new SubscriptionSessionDto
                    {
                        SessionDate = date,
                        DayOfWeek = day,
                        StartTime = schedule.StartTime,
                        EndTime = schedule.EndTime,
                        AttendanceStatus = AttendanceStatusEnum.Upcoming
                    });

                    remainingSessions -= hours;

                    if (remainingSessions <= 0)
                        break;
                }
            }

            return sessions;
        }
        private void ValidateSubscriptionSessions(SubscriptionDto input , Course course)
        {
            var clubDayOffs = course.Club.ClubDaysoff
                .ToList();

            var courseDayOffs = course.CourseDaysOff.ToList();
            var courseSchedules = course.CourseSchedule.ToList();

            var totalUnits = input.SubscriptionSessions
                .Sum(x => (int)(x.EndTime - x.StartTime).TotalHours);

            if (totalUnits != input.TotalSessions)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);

            foreach (var session in input.SubscriptionSessions)
            {
                var validSchedule = courseSchedules.Any(x =>  x.DayOfWeek == session.DayOfWeek 
                                                         && session.StartTime >= x.StartTime && session.EndTime <= x.EndTime);

                if (!validSchedule)
                    throw new AppException(ExceptionEnum.InvalidCourseScheduleSession);

                session.DayOfWeek = (int)session.SessionDate.DayOfWeek;
                if (session.SessionDate.Date < input.StartDate.Date ||
                    session.SessionDate.Date > input.EndDate.Date)
                    throw new AppException(ExceptionEnum.SessionOutsideSubscriptionPeriod);

                if (session.EndTime <= session.StartTime)
                    throw new AppException(ExceptionEnum.InvalidSessionTime);

                var clubClosed = clubDayOffs.Any(x =>
                    (x.Date != null && x.Date.Value.Date == session.SessionDate.Date) ||
                    (x.IsWeekly && x.DayOfWeek == session.SessionDate.DayOfWeek));

                if (clubClosed)
                    throw new AppException(ExceptionEnum.ClubHasDayOff);

                var courseClosed = courseDayOffs.Any(x =>
                    (x.Date.Date == session.SessionDate.Date));

                if (courseClosed)
                    throw new AppException(ExceptionEnum.CourseHasDayOff);

            }
        }
        private decimal CalculateSubscriptionTotal(int totalSessions, List<CoursePricePlan> plans, bool findBestPrice)
        {

            if (!plans.Any(x=>x.SessionCount==1))
                throw new AppException(ExceptionEnum.CoursePricePlanNotFound);

            CoursePricePlan bestPlan;
            if (findBestPrice)
            {
                bestPlan = plans
                    .Where(x => x.SessionCount <= totalSessions)
                    .OrderByDescending(x => x.SessionCount)
                    .First();
            }
            else
            {
                bestPlan = plans.Where(x => x.SessionCount == 1).First();
            }
            var pricePerSession = bestPlan.Price / bestPlan.SessionCount;

            return totalSessions * pricePerSession;
        }
        public  async Task<bool> IsDateHasSessions(long clubId ,long? courseId, DateTime date ,bool isWeekly)
        {
            if(globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type!= UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Any(x=>x == clubId))
                throw new AppException(ExceptionEnum.NotAuthorized);

            return await unitOfWork.Subscription.IsDateHasSessions(clubId, courseId, date, isWeekly);
        }
    }
}
