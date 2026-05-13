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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SwimGo.Infrastructure.Repositories
{
    public class PlayerRepository:Repository<Player>, IPlayerRepository
    {
        private readonly DbSet<Player> dbSet;
        private readonly GlobalInfo globalInfo;
        
        public PlayerRepository(SwimGoContext _econtext,GlobalInfo globalInfo):base(_econtext)
        {
            dbSet = context.Set<Player>();
            this.globalInfo = globalInfo;
        }
        public override async Task<Core.Repositories.Base.PagedResult<Player>> GetAllAsync(IPagingInputDto pagingInputDto)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Include(x => x.Subscriptions.Where(s => s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)));
            query =query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId)));

            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x=>x.ClubId==pagingInputDto.ClubId);
            }

            if (pagingInputDto.IsActive != null)
            {
                query = query.Where(x => x.IsActive == pagingInputDto.IsActive);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x => x.FullName.Contains(pagingInputDto.SearchTerm) || x.Phone.Contains(pagingInputDto.SearchTerm));
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Player>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<Player> GetWithChildrenAsync(long id)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Include(x => x.Club)
                .Include(x => x.Subscriptions.Where(s=>s.SubscriptionSessions.Any(ss=>ss.SessionDate>= currentDate))).ThenInclude(x=>x.SubscriptionSessions)
                .Include(x => x.Subscriptions.Where(s => s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate))).ThenInclude(x=>x.SubscriptionSchedule)
                .Include(x => x.Subscriptions.Where(s => s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate))).ThenInclude(x=>x.CourseType)
                .Include(x => x.Subscriptions.Where(s => s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate))).ThenInclude(x=>x.Course).ThenInclude(x=>x.Coach)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<bool> IsPhoneExistsAsync(long clubId , string phoneNumber, long? ignoreId = null)
        {
            var query = dbSet.AsNoTracking()
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId))
                .Where(x => x.ClubId==clubId && x.Phone == phoneNumber && !x.IsDeleted);
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() !=null)
                return true;

            return false;
        }
    }
}
