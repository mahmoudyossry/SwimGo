using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Helper;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using SwimGo.Infrastructure.UnitOfWorks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SwimGo.Infrastructure.Repositories
{
    public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
    {
        private readonly DbSet<Subscription> dbSet;
        private readonly GlobalInfo globalInfo;

        public SubscriptionRepository(SwimGoContext _econtext, GlobalInfo globalInfo)
            : base(_econtext)
        {
            dbSet = context.Set<Subscription>();
            this.globalInfo = globalInfo;
        }

        public async Task<Core.Repositories.Base.PagedResult<Subscription>> GetAllAsync(
            ISubscriptionPagingInputDto pagingInputDto
        )
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Where(x =>
                !x.IsDeleted
                && (
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId)
                )
            );

            query = query.Include(x => x.Player).Include(x => x.Course).Include(x => x.CourseType);
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x => x.ClubId == pagingInputDto.ClubId);
            }

            if (pagingInputDto.CourseId != null)
            {
                query = query.Where(x => x.CourseId == pagingInputDto.CourseId);
            }

            if (pagingInputDto.PlayerId != null)
            {
                query = query.Where(x => x.PlayerId == pagingInputDto.PlayerId);
            }

            if (pagingInputDto.Status != null)
            {
                query = query.Where(x => x.Status == pagingInputDto.Status);
            }

            if (pagingInputDto.IsRenew != null)
            {
                query = query.Where(x => x.IsRenew == pagingInputDto.IsRenew);
            }

            if (pagingInputDto.HasRemainingAmount != null)
            {
                query = query.Where(x =>
                    pagingInputDto.HasRemainingAmount.Value ? x.Remaining > 0 : x.Remaining == 0
                );
            }

            if (pagingInputDto.HasDiscount != null)
            {
                query = query.Where(x =>
                    pagingInputDto.HasDiscount.Value ? x.Discount > 0 : x.Discount == 0
                );
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x =>
                    x.Player.FullName.Contains(pagingInputDto.SearchTerm)
                    || x.Course.Name.Contains(pagingInputDto.SearchTerm)
                );
            }
            if (pagingInputDto.StartDate != null)
            {
                query = query.Where(x =>
                    x.StartDate >= DateOnly.FromDateTime(pagingInputDto.StartDate.Value)
                );
            }
            if (pagingInputDto.EndDate != null)
            {
                query = query.Where(x =>
                    x.StartDate <= DateOnly.FromDateTime(pagingInputDto.EndDate.Value.Date)
                );
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order
                .Skip(
                    (pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize
                )
                .Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Subscription>
            {
                Items = await page.ToListAsync(),
                TotalCount = total,
            };
        }

        public async Task<Subscription> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId)
                )
                .Include(x => x.SubscriptionSchedule)
                .Include(x => x.SubscriptionSessions)
                .Include(x => x.Payments)
                .Include(x => x.Player)
                .Include(x => x.Course)
                .Include(x => x.Club)
                .Include(x => x.CourseType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<Subscription> GetWithSessions(long id)
        {
            return await dbSet
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId)
                )
                .Include(x => x.SubscriptionSchedule)
                .Include(x => x.SubscriptionSessions)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<List<SubscriptionSession>> GetSessions(List<long> sessionsId)
        {
            return await context
                .Set<SubscriptionSession>()
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Contains(x.Subscription.ClubId)
                )
                .Where(x => sessionsId.Contains(x.Id))
                .ToListAsync();
        }

        public async Task<int> GetSessionsForUpdateAttendance(DateTime date)
        {
            return await context
                .Set<SubscriptionSession>()
                .Where(x =>
                    x.AttendanceStatus == AttendanceStatusEnum.Upcoming
                    && x.SessionDate < DateOnly.FromDateTime(date.Date)
                )
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.AttendanceStatus, AttendanceStatusEnum.Absent)
                .SetProperty(x => x.Note, "System marked as absent")
                );
        }

        public async Task<Subscription> GetWithPayments(long id)
        {
            return await dbSet
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId)
                )
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<Subscription> GetLastPlayerCourseSubscription(
            long playerId,
            long courseId
        )
        {
            return await dbSet
                .AsNoTracking()
                .Where(x => x.PlayerId == playerId && x.CourseId == courseId && !x.IsDeleted)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> IsDateHasSessions(
            long clubId,
            long? courseId,
            DateTime date,
            bool isWeekly
        )
        {
            var query = context.Set<SubscriptionSession>().AsQueryable().AsNoTracking();

            query = query
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.Subscription.ClubId)
                )
                .Where(x =>
                    isWeekly
                        ? x.DayOfWeek == (int)date.DayOfWeek
                        : x.SessionDate == DateOnly.FromDateTime(date)
                )
                .Where(x =>
                    x.Subscription.Course.ClubId == clubId
                    && x.AttendanceStatus == AttendanceStatusEnum.Upcoming
                );

            if (courseId != null)
                query = query.Where(x => x.Subscription.CourseId == courseId);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null)
                return false;

            return true;
        }

        public async Task<List<SubscriptionMonthCountDto>> GetLast3MonthsCount(long clubId)
        {
            var currentDate = EgyptDateTime.GetCurrentEgDateTime().Date;

            var months = Enumerable
                .Range(0, 3)
                .Select(i =>
                {
                    var date = new DateTime(currentDate.Year, currentDate.Month, 1).AddMonths(-i);

                    return new SubscriptionMonthCountDto
                    {
                        Year = date.Year,
                        Month = date.Month,
                        MonthName = date.ToString("MMMM"),
                    };
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            var startDate = new DateOnly(currentDate.Year, currentDate.Month, 1).AddMonths(-2);

            var query = dbSet.AsQueryable().AsNoTracking();

            if (clubId != 0)
            {
                query = query.Where(x => x.ClubId == clubId);
            }
            else
            {
                query = query.Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId)
                );
            }

            var dbResult = await query
                .Where(x => x.StartDate >= startDate)
                .GroupBy(x => new { x.StartDate.Year, x.StartDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count(),
                })
                .ToListAsync();

            foreach (var month in months)
            {
                month.Count =
                    dbResult
                        .FirstOrDefault(x => x.Year == month.Year && x.Month == month.Month)
                        ?.Count
                    ?? 0;
            }

            return months;
        }

        public async Task<List<SubscriptionLevelDto>> GetGroupedByLevel(DashboardInputDto inputDto)
        {
            var subscriptionsQuery = dbSet.AsQueryable().AsNoTracking();

            subscriptionsQuery = subscriptionsQuery
                .Where(x => x.StartDate >= inputDto.DateFrom);

            if (inputDto.ClubId.HasValue && inputDto.ClubId.Value != 0)
            {
                subscriptionsQuery = subscriptionsQuery
                    .Where(x => x.ClubId == inputDto.ClubId.Value);
            }
            else
            {
                subscriptionsQuery = subscriptionsQuery.Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId)
                );
            }

            var result = await context.Level
                .AsNoTracking()
                .GroupJoin(
                    subscriptionsQuery,
                    level => level.Id,
                    subscription => subscription.Course.LevelId,
                    (level, subscriptions) => new SubscriptionLevelDto
                    {
                        LevelId = level.Id,
                        LevelName = level.Name,
                        SubscriptionsCount = subscriptions.Count()
                    }
                )
                .ToListAsync();

            return result;
        }

        public async Task<AttendanceRateDto> GetAttendanceRate(DashboardInputDto inputDto)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime());

            var query = context.Set<SubscriptionSession>().AsQueryable().AsNoTracking();

            query = query.Where(x =>
                x.SessionDate >= inputDto.DateFrom && x.SessionDate < currentDate
            );

            if (inputDto.ClubId.HasValue && inputDto.ClubId.Value != 0)
            {
                query = query.Where(x => x.Subscription.ClubId == inputDto.ClubId.Value);
            }
            else
            {
                query = query.Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Any(y => y == x.Subscription.ClubId)
                );
            }

            // only completed sessions
            query = query.Where(x =>
                x.AttendanceStatus == AttendanceStatusEnum.Attended
                || x.AttendanceStatus == AttendanceStatusEnum.Absent
            );

            var totalSessions = await query.CountAsync();

            var attendedCount = await query.CountAsync(x =>
                x.AttendanceStatus == AttendanceStatusEnum.Attended
            );

            var attendanceRate =
                totalSessions == 0 ? 0 : (decimal)attendedCount * 100 / totalSessions;

            return new AttendanceRateDto
            {
                AttendedCount = attendedCount,
                TotalSessionsCount = totalSessions,
                AbsentCount = totalSessions - attendedCount,
                AttendanceRate = Math.Round(attendanceRate, 2),
            };
        }
        public async Task<List<TopCoachRevenueDto>> GetTopRevenueCoaches(DashboardInputDto inputDto)
        {
            var query = dbSet
                .AsNoTracking()
                .Where(x => x.StartDate >= inputDto.DateFrom);

            if (inputDto.ClubId.HasValue && inputDto.ClubId.Value != 0)
            {
                query = query.Where(x => x.ClubId == inputDto.ClubId.Value);
            }
            else
            {
                query = query.Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Contains(x.ClubId));
            }

            var result = await query
                .Select(x => new
                {
                    CoachId = x.Course.CoachId,
                    CoachName = x.Course.Coach.FullName,
                    Amount = x.Total,
                    Discount = x.Discount
                })
                .GroupBy(x => new
                {
                    x.CoachId,
                    x.CoachName
                })
                .Select(g => new TopCoachRevenueDto
                {
                    CoachId = g.Key.CoachId,
                    CoachName = g.Key.CoachName,
                    SubscriptionsCount = g.Count(),
                    TotalAmounts = g.Sum(x => x.Amount - x.Discount)
                })
                .OrderByDescending(x => x.TotalAmounts)
                .ThenByDescending(x => x.SubscriptionsCount)
                .Take(5)
                .ToListAsync();

            return result;
        }
        public async Task<RevenueSummaryDto> GetRevenueSummary(DashboardInputDto inputDto)
        {
            var query = dbSet
                .AsNoTracking()
                .Where(x => x.StartDate >= inputDto.DateFrom);

            if (inputDto.ClubId.HasValue && inputDto.ClubId.Value != 0)
            {
                query = query.Where(x => x.ClubId == inputDto.ClubId.Value);
            }
            else
            {
                query = query.Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || globalInfo.AssignedClubs.Contains(x.ClubId));
            }

            var result = await query
                .GroupBy(x => 1)
                .Select(g => new RevenueSummaryDto
                {
                    TotalSubscriptions = g.Count(),
                    TotalAmounts = g.Sum(x => x.Total),
                    TotalDiscounts = g.Sum(x => x.Discount)
                })
                .FirstOrDefaultAsync();

            return result ?? new RevenueSummaryDto();
        }
    }
}
