using SwimGo.Core.Entities;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface ICoachRepository : IRepository<Coach>
    {
        Task<Coach> GetWithChildrenAsync(long id);
        Task<bool> IsPhoneExistsAsync(long clubId, string phoneNumber, long? ignoreId = null);
    }
}
