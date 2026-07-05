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
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        private readonly DbSet<Payment> dbSet;
        private readonly GlobalInfo globalInfo;

        public PaymentRepository(SwimGoContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<Payment>();
            this.globalInfo = globalInfo;
        }
        public async Task<PaymentPageResult<Payment>> GetAllAsync(IPaymentPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId)));

            query = query.Include(x=>x.CourseType)
                .Include(x => x.Subscription).ThenInclude(x => x.Player);
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x => x.ClubId == pagingInputDto.ClubId);
            }

            if (pagingInputDto.IsExpense != null)
            {
                query = query.Where(x => x.IsExpense == pagingInputDto.IsExpense);
            }

            if (pagingInputDto.SubscriptionId != null)
            {
                query = query.Where(x => x.SubscriptionId == pagingInputDto.SubscriptionId);
            }

            if (pagingInputDto.CourseId != null)
            {
                query = query.Where(x => x.Subscription.CourseId == pagingInputDto.CourseId);
            }

            if (pagingInputDto.PlayerId != null)
            {
                query = query.Where(x => x.Subscription.PlayerId == pagingInputDto.PlayerId);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x =>
                x.Subscription.Id.ToString().Contains(pagingInputDto.SearchTerm)
                || x.Subscription.Player.FullName.Contains(pagingInputDto.SearchTerm));
            }
            if (pagingInputDto.StartDate != null)
            {
                query = query.Where(x => x.CreateDate.Date >= pagingInputDto.StartDate.Value.Date);
            }
            if (pagingInputDto.EndDate != null)
            {
                query = query.Where(x => x.CreateDate.Date <= pagingInputDto.EndDate.Value.Date);
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new PaymentPageResult<Payment>
            {
                Result = await page.ToListAsync(),
                Total = total ,
                TotalInput = await query.Where(x => x.Amount > 0).SumAsync(x => x.Amount),
                TotalOutput = await query.Where(x => x.Amount < 0).SumAsync(x => x.Amount),
                TotalCash = await query.Where(x => x.PaymentMethod != PaymentMethodEnum.Visa).SumAsync(x => x.Amount),
                TotalVisa = await query.Where(x => x.PaymentMethod == PaymentMethodEnum.Visa).SumAsync(x => x.Amount),
            };
        }

        public async Task<Payment> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.Subscription.ClubId))
                .Include(x=>x.CourseType)
                .Include(x => x.Subscription).ThenInclude(x => x.Course)
                .Include(x => x.Subscription).ThenInclude(x => x.Player)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
    }
}
