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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SwimGo.Infrastructure.Repositories
{
    public class PlayerRepository : Repository<Player>, IPlayerRepository
    {
        private readonly DbSet<Player> dbSet;
        private readonly GlobalInfo globalInfo;

        public PlayerRepository(SwimGoContext _econtext, GlobalInfo globalInfo)
            : base(_econtext)
        {
            dbSet = context.Set<Player>();
            this.globalInfo = globalInfo;
        }

        public override async Task<Core.Repositories.Base.PagedResult<Player>> GetAllAsync(
            IPagingInputDto pagingInputDto
        )
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Include(x =>
                x.Subscriptions.Where(s =>
                    s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                )
            );
            query = query.Where(x =>
                !x.IsDeleted
                && (
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || x.PlayerClubs.Any(pc => globalInfo.AssignedClubs.Contains(pc.ClubId))
                )
            );

            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x => x.PlayerClubs.Any(y => y.ClubId == pagingInputDto.ClubId));
            }

            if (pagingInputDto.IsActive != null)
            {
                query = query.Where(x => x.IsActive == pagingInputDto.IsActive);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x =>
                    x.FullName.Contains(pagingInputDto.SearchTerm)
                    || x.Phone.Contains(pagingInputDto.SearchTerm)
                );
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order
                .Skip(
                    (pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize
                )
                .Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Player>
            {
                Items = await page.ToListAsync(),
                TotalCount = total,
            };
        }

        public async Task<Player> GetWithChildrenAsync(long id)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            return await dbSet
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || x.PlayerClubs.Any(pc => globalInfo.AssignedClubs.Contains(pc.ClubId))
                )
                .Include(x=>x.Parent)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        globalInfo.AssignedClubs.Contains(s.ClubId)
                        && s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.SubscriptionSessions)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        globalInfo.AssignedClubs.Contains(s.ClubId)
                        && s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.SubscriptionSchedule)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        globalInfo.AssignedClubs.Contains(s.ClubId)
                        && s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.CourseType)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        globalInfo.AssignedClubs.Contains(s.ClubId)
                        && s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.Course)
                        .ThenInclude(x => x.Coach)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<Player> GetWithChildrenForPlayerAsync(long id)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            return await dbSet
                .Where(x =>
                    (globalInfo.Type == UserTypeEnum.Player && globalInfo.UserId == x.UserId)
                    || (
                        globalInfo.Type == UserTypeEnum.Parent
                        && x.ParentId == globalInfo.AccountUserId
                    )
                )
                .Include(x=>x.PlayerClubs)
                .Include(x=>x.Parent)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.SubscriptionSessions)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.SubscriptionSchedule)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.CourseType)
                .Include(x =>
                    x.Subscriptions.Where(s =>
                        s.SubscriptionSessions.Any(ss => ss.SessionDate >= currentDate)
                    )
                )
                    .ThenInclude(x => x.Course)
                        .ThenInclude(x => x.Coach)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        public async Task<Player> GetWithClubsForPlayerAsync(long id)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            return await dbSet
                .Where(x =>
                    (globalInfo.Type == UserTypeEnum.Player && globalInfo.UserId == x.UserId)
                    || (
                        globalInfo.Type == UserTypeEnum.Parent
                        && x.ParentId == globalInfo.AccountUserId
                    )
                )
                .Include(x=>x.PlayerClubs).ThenInclude(x=>x.Club)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<Player> GetByIdWithUser(long id)
        {
            var query = dbSet
                .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Parent)
                    .ThenInclude(x => x.User)
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || x.PlayerClubs.Any(pc => globalInfo.AssignedClubs.Contains(pc.ClubId))
                );

            return await query.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsPhoneExistsAsync(
            long clubId,
            string phoneNumber,
            long? ignoreId = null
        )
        {
            var query = dbSet
                .AsNoTracking()
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || x.PlayerClubs.Any(pc => globalInfo.AssignedClubs.Contains(pc.ClubId))
                )
                .Where(x =>
                    x.PlayerClubs.Any(pc => pc.ClubId == clubId)
                    && x.Phone == phoneNumber
                    && !x.IsDeleted
                );
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() != null)
                return true;

            return false;
        }

        public async Task<List<Player>> GetAllActiveInCourse(long courseId)
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            return await dbSet
                .AsQueryable()
                .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Parent).ThenInclude(x => x.User)
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || x.PlayerClubs.Any(pc => globalInfo.AssignedClubs.Contains(pc.ClubId))
                )
                .Where(x =>
                    !x.IsDeleted
                    && x.Subscriptions.Any(s =>
                        !s.IsDeleted
                        && s.CourseId == courseId
                        && s.Status != (int)SubscriptionStatusEnum.Cancelled
                        && s.SubscriptionSessions.Any(ss =>
                            ss.SessionDate >= currentDate && ss.SessionDate < currentDate
                        )
                    )
                )
                .ToListAsync();
        }

        public async Task<List<Player>> GetAllLastMonthActive(long? courseId )
        {
            var currentDate = DateOnly.FromDateTime(EgyptDateTime.GetCurrentEgDateTime().Date);
            var startOfThisMonth = new DateOnly(currentDate.Year, currentDate.Month, 1);
            var startOfLastMonth = startOfThisMonth.AddMonths(-1);

            return await dbSet
                .AsQueryable()
                .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Parent).ThenInclude(x => x.User)
                .Where(x =>
                    globalInfo.Type == UserTypeEnum.Admin
                    || globalInfo.Type == UserTypeEnum.SubAdmin
                    || x.PlayerClubs.Any(pc => globalInfo.AssignedClubs.Contains(pc.ClubId))
                )
                .Where(x =>
                    !x.IsDeleted
                    && x.Subscriptions.Any(s =>
                        !s.IsDeleted
                        && (courseId == null || s.CourseId == courseId)
                        && s.Status != (int)SubscriptionStatusEnum.Cancelled
                        && s.StartDate < startOfThisMonth && s.EndDate >= startOfLastMonth
                    )
                    && !x.Subscriptions.Any(s =>
                !s.IsDeleted
                && (courseId == null || s.CourseId == courseId)
                && s.Status != (int)SubscriptionStatusEnum.Cancelled
                && s.EndDate > startOfThisMonth
            )
                )
                .ToListAsync();
        }

        public async Task<Player> GetPlayerByPhone(string phoneNumber, long? ignoreId = null)
        {
            var query = dbSet
                .Include(x => x.PlayerClubs)
                .Include(x => x.Subscriptions)
                .Include(x => x.Parent)
                .Where(x => x.Phone == phoneNumber && !x.IsDeleted);
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() != null)
                return await query.FirstOrDefaultAsync();

            return null;
        }

        public async Task<Parent> GetParentByPhone(string phoneNumber, long? ignoreId = null)
        {
            var query = context.Set<Parent>().Where(x => x.Phone == phoneNumber && !x.IsDeleted);
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() != null)
                return await query.FirstOrDefaultAsync();

            return null;
        }

        public async Task<Player> GetPlayerByUserId(string userId, long? ignoreId = null)
        {
            var query = context.Set<Player>().Where(x => x.UserId == userId && !x.IsDeleted);
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() != null)
                return await query.FirstOrDefaultAsync();

            return null;
        }

        public async Task<Parent> GetParentByUserId(string userId, long? ignoreId = null)
        {
            var query = context.Set<Parent>().Where(x => x.UserId == userId && !x.IsDeleted);
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() != null)
                return await query.FirstOrDefaultAsync();

            return null;
        }

        public async Task<List<Player>> GetPlayerChildren(long parentId)
        {
            var query = context
                .Set<Player>()
                .AsNoTracking()
                .Where(x => x.ParentId == parentId && !x.IsDeleted);

            return await query.ToListAsync();
        }

        public async Task<bool> IsParentPhoneExistsAsync(string phoneNumber, long? ignoreId = null)
        {
            var query = context.Set<Parent>().AsNoTracking().Where(x => x.Phone == phoneNumber && !x.IsDeleted);
            if (ignoreId.HasValue)
                query = query.Where(x => x.Id != ignoreId);

            if (await query.FirstOrDefaultAsync() != null)
                return true;

            return false;
        }

        public async Task<Parent> AddParentAsync(Parent entity)
        {
            await context.Set<Parent>().AddAsync(entity);
            return entity;
        }
    }
}
