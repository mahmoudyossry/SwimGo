using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Authorization;
using SwimGo.Core.Repositories;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.Repositories
{
    public class PermissionRepository : Repository<Permission>, IPermissionRepository
    {
        private readonly DbSet<Permission> dbSet;

        public PermissionRepository(SwimGoContext _econtext) : base(_econtext)
        {
            dbSet = context.Set<Permission>();
        }

        public async Task<List<Permission>> GetAllAsList()
        {
            return await dbSet.AsQueryable().ToListAsync();

        }
    }
}
