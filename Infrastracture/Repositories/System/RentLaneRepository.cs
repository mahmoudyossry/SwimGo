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
    public class RentLaneRepository:Repository<RentLane>, IRentLaneRepository
    {
        private readonly DbSet<RentLane> dbSet;
        private readonly GlobalInfo globalInfo;

        public RentLaneRepository(SwimGoContext _econtext,GlobalInfo globalInfo):base(_econtext)
        {
            dbSet = context.Set<RentLane>();
            this.globalInfo = globalInfo;
        }
        public override async Task<Core.Repositories.Base.PagedResult<RentLane>> GetAllAsync(IPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query =query.Where(x => 
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId)));
            query = query.Include(x => x.Club);
            query = query.Include(x => x.Coach);
            query = query.Include(x => x.CourseType);
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x=>x.ClubId==pagingInputDto.ClubId);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x => x.Coach.FullName.Contains(pagingInputDto.SearchTerm) || x.Coach.Phone.Contains(pagingInputDto.SearchTerm));
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<RentLane>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<RentLane> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.Club)
                .Include(x => x.Coach)
                .Include(x => x.CourseType)
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<RentLane>> GetAllForPoolMap(long? coachId, DateTime courseDateTime)
        {
            var dateOnly = DateOnly.FromDateTime(courseDateTime);
            var dayOfWeek =(int) dateOnly.DayOfWeek;
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Include(x => x.Coach).Include(x=>x.RentLaneDays.Where(y => y.DayOfWeek == dayOfWeek));
            query = query.Where(x =>
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                        && x.StartDate >= dateOnly && x.StartDate <= dateOnly && x.RentLaneDays.Any(y => y.DayOfWeek == dayOfWeek)
                        && (!coachId.HasValue || x.CoachId == coachId.Value));
            return await query.ToListAsync();
        }
    }
}
