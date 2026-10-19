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
using SwimGo.Core.Repositories.Base;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastracture.Migrations;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
            input.IsRenew = false;
            await ValidateSubscription(input);
            var lastPlayerCourseSub = await unitOfWork.Subscription.GetLastPlayerCourseSubscription(input.PlayerId, input.CourseId);
            if (lastPlayerCourseSub != null)
            {
                input.IsRenew = true;
                if (lastPlayerCourseSub.Remaining > 0)
                    throw new AppException(ExceptionEnum.PayAllRemainAmount);
                if (input.StartDate < lastPlayerCourseSub.EndDate)
                    throw new AppException(ExceptionEnum.OverlappingSubscription);
            }
            input.StartDate = input.SubscriptionSessions.FirstOrDefault().SessionDate;
            input.EndDate = input.SubscriptionSessions.LastOrDefault().SessionDate;
            var entity = mapper
                .Map<Subscription>(input);
            foreach (var s in entity.SubscriptionSessions)
            {
                s.PlayerId = input.PlayerId;
            }
            var subscription = await unitOfWork.Subscription.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            var response = mapper.Map<SubscriptionDto>(subscription);
            return response;
        }
        public  async Task<bool> TransferCourse(TransferSubscriptionDto input)
        {
            var entity = await unitOfWork.Subscription.GetWithSessions(input.SubscriptionId);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            var newCourse = await unitOfWork.Course.GetWithChildrenForValidationAsync(input.NewCourseId);
            if(newCourse == null)
                throw new AppException(ExceptionEnum.CourseNotExist);
            var remainingSessions = entity.SubscriptionSessions.Where(x => x.SessionDate >= input.TransferFromDate).ToList();
            if (remainingSessions.Count == 0)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            ValidateTransferSessions(input.SubscriptionSessions, remainingSessions, newCourse);
            var newSessions= input.SubscriptionSessions.ToList();
            entity.CourseId = input.NewCourseId;
            entity.IsCourseChanged=true;
            entity.EndDate=newSessions.Last().SessionDate;
            for (int i = 0; i < remainingSessions.Count; i++)
            {
                var oldSession = remainingSessions[i];
                var newSession = newSessions[i];
                oldSession.DayOfWeek = newSession.DayOfWeek;
                oldSession.SessionDate = newSession.SessionDate;
                oldSession.StartTime = newSession.StartTime;
                oldSession.EndTime = newSession.EndTime;
            }
            return await unitOfWork.CompleteAsync() > 0;

        }
        public  async Task<bool> PayRemain(PaymentDto input)
        {
            if(input.Amount <= 0)
                throw new AppException(ExceptionEnum.InvalidAmount);

            var entity = await unitOfWork.Subscription.GetWithPayments(input.SubscriptionId);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            if (input.Amount > entity.Remaining)
                throw new AppException(ExceptionEnum.InvalidAmount);
            entity.Remaining -= input.Amount;
            entity.Paid += input.Amount;
            var payment = mapper.Map<Payment>(input);
            payment.CourseTypeId = entity.CourseTypeId;
            payment.ClubId = entity.ClubId;
            if (entity.Payments == null)
                entity.Payments = new List<Payment>();
            entity.Payments.Add(payment);

            return await unitOfWork.CompleteAsync() > 0;

        }
        public  async Task<bool> CancelSubscription(PaymentDto input)
        {
            if(input.Amount < 0)
                throw new AppException(ExceptionEnum.InvalidAmount);

            var entity = await unitOfWork.Subscription.GetWithPayments(input.SubscriptionId);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            if (input.Amount > entity.Paid)
                throw new AppException(ExceptionEnum.InvalidAmount);
            entity.Remaining += input.Amount;
            entity.Paid -= input.Amount;
            entity.Status = (int)SubscriptionStatusEnum.Cancelled;
            if (input.Amount > 0)
            {
                var payment = mapper.Map<Payment>(input);
                if (entity.Payments == null)
                    entity.Payments = new List<Payment>();
                payment.Amount = payment.Amount * -1;
                payment.ClubId = entity.ClubId;
                payment.CourseTypeId = entity.CourseTypeId;
                payment.Notes =string.IsNullOrEmpty( payment.Notes)? "Refund for cancelled subscription": payment.Notes;
                entity.Payments.Add(payment);
            }

            return await unitOfWork.CompleteAsync() > 0;

        }
        public async Task<bool> TakeAttendance(List<AttendanceSubscriptionDto> input)
        {
            var sessions = await unitOfWork.Subscription.GetSessions(input.Select(x => x.SessionId).ToList());
            foreach(var session in sessions)
            {
                var attendance = input.FirstOrDefault(x => x.SessionId == session.Id);
                if (attendance != null && session.AttendanceStatus != AttendanceStatusEnum.Attended)
                {
                    session.AttendanceStatus = AttendanceStatusEnum.Attended;
                    session.Note = attendance.Note;
                }
            }
            return await unitOfWork.CompleteAsync() > 0;

        }

        public async Task ValidateSubscription(SubscriptionDto input)
        {
            if (input.EndDate < input.StartDate)
                throw new AppException(ExceptionEnum.InvalidSubcriptionDate);
            if (input.StartDate < DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime()))
                throw new AppException(ExceptionEnum.InvalidSubcriptionDate);
            if (input.TotalSessions < 1)
                throw new AppException(ExceptionEnum.InvalidSlotDuration);
            if (input.Total != input.Paid + input.Remaining + input.Discount)
                throw new AppException(ExceptionEnum.InvalidAmount);
            if (input.SubscriptionSchedule.Count() < 1 || input.SubscriptionSessions.Count() < 1)
                throw new AppException(ExceptionEnum.SubscriptionScheduleRequired);
            if(input.Payments.Sum(x => x.Amount) != input.Paid)
                throw new AppException(ExceptionEnum.InvalidPaidAmount);
            if(input.Discount < 0 || input.Discount > input.Total)
                throw new AppException(ExceptionEnum.InvalidDiscount);

            var course = await unitOfWork.Course.GetWithChildrenForValidationAsync(input.CourseId);
            input.ClubId = course.ClubId;
            input.CourseTypeId=course.CourseTypeId;
            foreach(var payment in input.Payments)
            {
                payment.CourseTypeId = course.CourseTypeId;
                payment.ClubId=course.ClubId;
            }
            var total=CalculateSubscriptionTotal(input.TotalSessions, course.CoursePricePlan.ToList(),course.CalcBestPrice);
            if(total != input.Total)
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
            for (var date = subscription.StartDate;
                 date <= subscription.EndDate && remainingSessions > 0;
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
                    (x.Date != null && x.Date.Value == date) ||
                    (x.IsWeekly && (int)x.DayOfWeek == day));
                if (clubClosed)
                    continue;

                // Course DayOff
                var courseClosed = course.CourseDaysOff.Any(x => x.Date == date);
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
                if (session.SessionDate < input.StartDate ||
                    session.SessionDate > input.EndDate)
                    throw new AppException(ExceptionEnum.SessionOutsideSubscriptionPeriod);

                if (session.EndTime <= session.StartTime)
                    throw new AppException(ExceptionEnum.InvalidSessionTime);

                var clubClosed = clubDayOffs.Any(x =>
                    (x.Date != null && x.Date.Value == session.SessionDate) ||
                    (x.IsWeekly && x.DayOfWeek == session.SessionDate.DayOfWeek));

                if (clubClosed)
                    throw new AppException(ExceptionEnum.ClubHasDayOff);

                var courseClosed = courseDayOffs.Any(x =>
                    (x.Date == session.SessionDate));

                if (courseClosed)
                    throw new AppException(ExceptionEnum.CourseHasDayOff);

            }
        }

        private void ValidateTransferSessions(ICollection<SubscriptionSessionDto> newSessions , List<SubscriptionSession> remainingSessions, Course course)
        {
            var clubDayOffs = course.Club.ClubDaysoff
                .ToList();

            var courseDayOffs = course.CourseDaysOff.ToList();
            var courseSchedules = course.CourseSchedule.ToList();
 
            if (remainingSessions.Count != newSessions.Count)
                throw new AppException(ExceptionEnum.InvalidSessionsCount);
            foreach (var session in newSessions)
            {
                var validSchedule = courseSchedules.Any(x =>  x.DayOfWeek == session.DayOfWeek 
                                                         && session.StartTime >= x.StartTime && session.EndTime <= x.EndTime);

                if (!validSchedule)
                    throw new AppException(ExceptionEnum.InvalidCourseScheduleSession);

                if (session.EndTime <= session.StartTime)
                    throw new AppException(ExceptionEnum.InvalidSessionTime);

                var clubClosed = clubDayOffs.Any(x =>
                    (x.Date != null && x.Date.Value == session.SessionDate) ||
                    (x.IsWeekly && x.DayOfWeek == session.SessionDate.DayOfWeek));

                if (clubClosed)
                    throw new AppException(ExceptionEnum.ClubHasDayOff);

                var courseClosed = courseDayOffs.Any(x =>
                    (x.Date == session.SessionDate));

                if (courseClosed)
                    throw new AppException(ExceptionEnum.CourseHasDayOff);

            }
        }
        private decimal CalculateSubscriptionTotal(int totalSessions, List<CoursePricePlan> plans, bool findBestPrice)
        {

            if (!findBestPrice && !plans.Any(x=>x.IsDefaultPlan))
                throw new AppException(ExceptionEnum.CoursePricePlanNotFound);

            CoursePricePlan bestPlan = plans.FirstOrDefault(x => x.SessionCount == totalSessions);
            if (bestPlan == null)
            {
                if (findBestPrice)
                {
                    bestPlan = plans
                        .Where(x => x.SessionCount <= totalSessions)
                        .OrderByDescending(x => x.SessionCount)
                        .First();
                }
                else
                {
                    bestPlan = plans.Where(x => x.IsDefaultPlan).First();
                }
            }
            var pricePerSession =bestPlan.Price / bestPlan.SessionCount;
            decimal total = pricePerSession * totalSessions;
            return Math.Ceiling(total);
        }
        public  async Task<bool> IsDateHasSessions(long clubId ,long? courseId, DateTime date ,bool isWeekly)
        {
            if(globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type!= UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Any(x=>x == clubId))
                throw new AppException(ExceptionEnum.NotAuthorized);

            return await unitOfWork.Subscription.IsDateHasSessions(clubId, courseId, date, isWeekly);
        }
    }
}
