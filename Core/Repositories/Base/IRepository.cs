using SwimGo.Core.IDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Repositories.Base
{
    public interface IRepository<T> where T : class
    {
        Task<PagedResult<T>> GetAllAsync(IPagingInputDto pagingInputDto);
        IQueryable<T> AsQueryable();
        Task<T> GetByIdAsync(long id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task<IList<T>> AddRangeAsync(IList<T> entity);
        Task DeleteAsync(T entity);
        Task DeleteAsync(IEnumerable<T> entities);
    }
    public class PagedResult<T>
    {
        public ICollection<T> Items { get; set; }

        public int TotalCount { get; set; }
    }
}
