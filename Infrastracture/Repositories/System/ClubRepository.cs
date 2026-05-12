using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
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
using SwimGo.Core.Global.Enum;

namespace SwimGo.Infrastructure.Repositories
{
    public class ClubRepository:Repository<Club>, IClubRepository
    {
        private readonly DbSet<Club> dbSet;
        private readonly GlobalInfo globalInfo;

        public ClubRepository(SwimGoContext _econtext,GlobalInfo globalInfo):base(_econtext)
        {
            dbSet = context.Set<Club>();
            this.globalInfo = globalInfo;
        }
        public override async Task<Core.Repositories.Base.PagedResult<Club>> GetAllAsync(IPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable();
            
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            query=query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.Id)));

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x => x.Id == pagingInputDto.ClubId);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x => x.Name.Contains(pagingInputDto.SearchTerm));
            }

            if (pagingInputDto.IsActive != null)
            {
                query = query.Where(x => x.IsActive == pagingInputDto.IsActive);
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Club>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<Club> GetWithChildren(long id)
        {
            return await dbSet
                .Where(x=>globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.Id))
                .Include(x=>x.ClubDaysoff).Include(x=>x.ClubCourseDays)
                .Include(x=>x.AgeGroups).Include(x=>x.Levels).Include(x=>x.CourseTypes)
                            .FirstOrDefaultAsync(x => x.Id == id );
        }
    }
}
