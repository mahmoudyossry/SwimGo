using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using SwimGo.Infrastructure.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SwimGo.Infrastructure.Repositories
{
    public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
    {
        private readonly DbSet<Subscription> dbSet;
        private readonly GlobalInfo globalInfo;

        public SubscriptionRepository(SwimGoContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<Subscription>();
            this.globalInfo = globalInfo;
        }
        public async Task<Core.Repositories.Base.PagedResult<Subscription>> GetAllAsync(ISubscriptionPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId)));

            query = query.Include(x => x.Player).Include(x => x.Course).Include(x=>x.CourseType);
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
                query = query.Where(x => pagingInputDto.HasRemainingAmount.Value ? x.Remaining > 0 : x.Remaining == 0 );
            }

            if (pagingInputDto.HasDiscount != null)
            {
                query = query.Where(x => pagingInputDto.HasDiscount.Value ? x.Discount > 0 : x.Discount == 0 );
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x => x.Player.FullName.Contains(pagingInputDto.SearchTerm)
                                            || x.Course.Name.Contains(pagingInputDto.SearchTerm));
            }
            if (pagingInputDto.StartDate != null)
            {
                query = query.Where(x => x.StartDate >= DateOnly.FromDateTime(pagingInputDto.StartDate.Value));
            }
            if (pagingInputDto.EndDate != null)
            {
                query = query.Where(x => x.StartDate <= DateOnly.FromDateTime(pagingInputDto.EndDate.Value.Date));
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Subscription>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<Subscription> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.SubscriptionSchedule).Include(x => x.SubscriptionSessions).Include(x => x.Payments)
                .Include(x => x.Player).Include(x => x.Course).Include(x=>x.Club).Include(x=>x.CourseType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<Subscription> GetWithSessions(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.SubscriptionSchedule).Include(x => x.SubscriptionSessions)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<List<SubscriptionSession>> GetSessions(List<long> sessionsId)
        {
            return await context.Set<SubscriptionSession>()
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Contains(x.Subscription.ClubId))
                .Where(x => sessionsId.Contains(x.Id)).ToListAsync();
        }
        public async Task<List<SubscriptionSession>> GetSessionsForUpdateAttendance(DateTime date)
        {
            return await context.Set<SubscriptionSession>()
                .Where(x => x.AttendanceStatus==AttendanceStatusEnum.Upcoming && x.SessionDate < DateOnly.FromDateTime(date.Date)).ToListAsync();
        }

        public async Task<Subscription> GetWithPayments(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        public async Task<Subscription> GetLastPlayerCourseSubscription(long playerId, long courseId)
        {
            return await dbSet.AsNoTracking()
                .Where(x => x.PlayerId == playerId && x.CourseId == courseId && !x.IsDeleted)
                .OrderByDescending(x => x.StartDate).FirstOrDefaultAsync();
        }

        public async Task<bool> IsDateHasSessions(long clubId, long? courseId, DateTime date, bool isWeekly)
        {
            var query = context.Set<SubscriptionSession>().AsQueryable().AsNoTracking();

            query = query.Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.Subscription.ClubId))
                .Where(x => isWeekly ? x.DayOfWeek == (int)date.DayOfWeek : x.SessionDate == DateOnly.FromDateTime(date))
                .Where(x => x.Subscription.Course.ClubId == clubId && x.AttendanceStatus == AttendanceStatusEnum.Upcoming);

            if(courseId != null)
                query=query.Where(x=>x.Subscription.CourseId == courseId);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null)
                return false;

            return true;
        }
    }
}
