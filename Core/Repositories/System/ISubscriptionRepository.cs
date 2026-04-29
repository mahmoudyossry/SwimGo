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
        Task<bool> IsDateHasSessions(long clubId, long? courseId, DateTime date, bool isWeekly);
    }
}
