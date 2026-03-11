using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
using SwimGo.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.Repositories.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly SwimGoContext context;
        private readonly DbSet<T> dbSet;

        public Repository(SwimGoContext _econtext)
        {
            context = _econtext;
            dbSet = context.Set<T>();
        }
        public virtual async Task<T> AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            return entity;
        }

        public virtual async Task<IList<T>> AddRangeAsync(IList<T> entity)
        {
            await dbSet.AddRangeAsync(entity);
            return entity;
        }

        public virtual Task DeleteAsync(T entity)
        {
            dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public virtual Task DeleteAsync(IEnumerable<T> entities)
        {
            dbSet.RemoveRange(entities);
            return Task.CompletedTask;
        }

        public virtual async Task<Core.Repositories.Base.PagedResult<T>> GetAllAsync(IPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable();

            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (!string.IsNullOrWhiteSpace(pagingInputDto.SearchTerm))
            {
                var props = typeof(T)
                    .GetProperties()
                    .Where(prop =>
                        Attribute.IsDefined(prop, typeof(FilterAttribute)) &&
                        prop.PropertyType == typeof(string));

                var conditions = new List<string>();

                foreach (var p in props)
                {
                    conditions.Add($"{p.Name}.Contains(@0)");
                }

                if (conditions.Any())
                {
                    var condition = string.Join(" OR ", conditions);
                    query = query.Where(condition, pagingInputDto.SearchTerm);
                }
            }

            var orderExpression = $"{pagingInputDto.OrderByField} {pagingInputDto.OrderType}";
            var order = query.OrderBy(orderExpression);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();
            return new Core.Repositories.Base.PagedResult<T>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public virtual async Task<T> GetByIdAsync(long id)
        {
            return await context.Set<T>().FindAsync(id);
        }
        public Task UpdateAsync(T entity)
        {
            dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public virtual IQueryable<T> AsQueryable()
        {
            return dbSet.AsQueryable<T>();
        }
    }
}
