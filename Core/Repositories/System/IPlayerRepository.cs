using SwimGo.Core.Entities;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface IPlayerRepository : IRepository<Player>
    {
        Task<Player> GetWithChildrenAsync(long id);
        Task<bool> IsPhoneExistsAsync(long clubId, string phone, long? ignoreId = null);
    }
}
