using SwimGo.Core.Entities;

using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Repositories
{
    public interface ISubscriptionRepository : IRepository<Subscription>
    {
        Task<Core.Repositories.Base.PagedResult<Subscription>> GetAllAsync(ISubscriptionPagingInputDto pagingInputDto);
        Task<Subscription> GetWithChildrenAsync(long id);
        Task<Subscription> GetWithPayments(long id);
        Task<Subscription> GetLastPlayerCourseSubscription(long playerId, long courseId);
        Task<Subscription> GetWithSessions(long id);
        Task<List<SubscriptionSession>> GetSessions(List<long> sessionsId);
        Task<List<SubscriptionSession>> GetSessionsForUpdateAttendance(DateTime date);
        Task<bool> IsDateHasSessions(long clubId, long? courseId, DateTime date, bool isWeekly);
        Task<List<SubscriptionMonthCountDto>> GetLast3MonthsCount(long clubId);
        Task<List<SubscriptionLevelDto>> GetGroupedByLevel(DashboardInputDto inputDto);
        Task<AttendanceRateDto> GetAttendanceRate(DashboardInputDto inputDto);
        Task<List<TopCoachRevenueDto>> GetTopRevenueCoaches(DashboardInputDto inputDto);
        Task<RevenueSummaryDto> GetRevenueSummary(DashboardInputDto inputDto);
    }
}
