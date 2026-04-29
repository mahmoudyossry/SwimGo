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
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Core.Repositories.Base.PagedResult<Payment>> GetAllAsync(IPaymentPagingInputDto pagingInputDto);
        Task<Payment> GetWithChildrenAsync(long id);
    }
}
