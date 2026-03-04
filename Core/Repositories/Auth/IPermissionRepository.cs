using SwimGo.Core.Entities.Authorization;
using SwimGo.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Repositories
{
    public interface IPermissionRepository : IRepository<Permission>
    {
        Task<List<Permission>> GetAllAsList();

    }
}
