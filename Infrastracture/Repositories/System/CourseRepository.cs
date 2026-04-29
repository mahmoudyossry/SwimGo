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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SwimGo.Infrastructure.Repositories
{
    public class CourseRepository:Repository<Course>, ICourseRepository
    {
        private readonly DbSet<Course> dbSet;
        private readonly GlobalInfo globalInfo;

        public CourseRepository(SwimGoContext _econtext,GlobalInfo globalInfo):base(_econtext)
        {
            dbSet = context.Set<Course>();
            this.globalInfo = globalInfo;
        }
        public  async Task<Core.Repositories.Base.PagedResult<Course>> GetAllAsync(ICoursePagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query =query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId)));

            query = query.Include(x => x.Club).Include(x=>x.Coach).Include(x=>x.CourseSchedule)
                .Include(x=>x.CourseDaysOff).Include(x=>x.CoursePricePlan);

            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x=>x.ClubId==pagingInputDto.ClubId);
            }

            if (pagingInputDto.CourseDays?.Any() == true)
            {
                query = query.Where(x =>
                                    pagingInputDto.CourseDays.All(day => x.CourseSchedule.Any(s => s.DayOfWeek == day)));
            }

            if (pagingInputDto.Level != null)
            {
                query = query.Where(x=>x.Level==pagingInputDto.Level);
            }

            if (pagingInputDto.AgeGroup != null)
            {
                query = query.Where(x=>x.AgeGroup==pagingInputDto.AgeGroup);
            }

            if (pagingInputDto.Gender != null)
            {
                query = query.Where(x=>x.Gender==pagingInputDto.Gender);
            }

            if (pagingInputDto.IsActive != null)
            {
                query = query.Where(x => x.IsActive == pagingInputDto.IsActive);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x => x.Name.Contains(pagingInputDto.SearchTerm));
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Course>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<Course> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.Club).Include(x => x.Coach)
                .Include(x=>x.CourseSchedule).Include(x => x.CoursePricePlan).Include(x => x.CourseDaysOff)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        public async Task<Course> GetWithChildrenForValidationAsync(long id)
        {
            return await dbSet.AsNoTracking()
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.Club).ThenInclude(x => x.ClubDaysoff)
                .Include(x=>x.CourseSchedule).Include(x => x.CoursePricePlan).Include(x => x.CourseDaysOff)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        public async Task<List<LaneCapacityDto>> GetReservedCapacity(long clubId, DateTime? courseStartDate, DayOfWeek day, TimeSpan slotFrom, TimeSpan slotTo)
        {
            var schedules = await dbSet.Where(x => x.ClubId == clubId && x.EndDate > courseStartDate.Value && !x.IsDeleted)
                                .SelectMany(x => x.CourseSchedule)
                                .Where(s => s.DayOfWeek == (int)day && s.StartTime < slotTo && s.EndTime > slotFrom)
                                .Select(s => new
                                {
                                    Lane = s.LaneId,
                                    Start = s.StartTime,
                                    End = s.EndTime,
                                    Capacity = s.Course.MaxPlayersPerSlot
                                })
                                .ToListAsync();

            var result = new List<LaneCapacityDto>();

            for (var t = slotFrom; t < slotTo; t = t.Add(TimeSpan.FromHours(1)))
            {
                var hourEnd = t.Add(TimeSpan.FromHours(1));

                var groups = schedules
                    .Where(s => s.Start < hourEnd && s.End > t)
                    .GroupBy(s => s.Lane)
                    .Select(g => new LaneCapacityDto
                    {
                        LaneNumber = g.Key,
                        HourFrom = t,
                        HourTo = hourEnd,
                        ReservedCapacity = g.Sum(x => x.Capacity)
                    });

                result.AddRange(groups);
            }

            return result;
        }

    }
}
