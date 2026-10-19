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
    public class CoachCardRepository:Repository<CoachCard>, ICoachCardRepository
    {
        private readonly DbSet<CoachCard> dbSet;
        private readonly GlobalInfo globalInfo;

        public CoachCardRepository(SwimGoContext _econtext,GlobalInfo globalInfo):base(_econtext)
        {
            dbSet = context.Set<CoachCard>();
            this.globalInfo = globalInfo;
        }
        public override async Task<Core.Repositories.Base.PagedResult<CoachCard>> GetAllAsync(IPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query =query.Where(x => 
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId)));
            query = query.Include(x => x.Club).Include(x=>x.Coach);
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

            return new Core.Repositories.Base.PagedResult<CoachCard>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<CoachCard> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.Club)
                .Include(x => x.CourseType)
                .Include(x => x.Payments)
                .Include(x => x.CoachCardAttendances)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
