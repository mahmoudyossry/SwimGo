using SwimGo.Core.Entities;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface IPlayerRepository : IRepository<Player>
    {
        Task<Player> GetWithChildrenAsync(long id);
        Task<Player> GetWithChildrenForPlayerAsync(long id);
        Task<Player> GetWithClubsForPlayerAsync(long id);
        Task<Player> GetPlayerByPhone(string phoneNumber, long? ignoreId = null);
        Task<Player> GetPlayerByUserId(string userId, long? ignoreId = null);
        Task<Parent> GetParentByUserId(string userId, long? ignoreId = null);
        Task<List<Player>> GetAllActiveInCourse(long courseId);
        Task<List<Player>> GetAllLastMonthActive(long? courseId);
        Task<bool> IsPhoneExistsAsync(long clubId, string phone, long? ignoreId = null);
        Task<bool> IsParentPhoneExistsAsync(string phoneNumber, long? ignoreId = null);
        Task<Parent> AddParentAsync(Parent entity);
        Task<Parent> GetParentByPhone(string phoneNumber, long? ignoreId = null);
        Task<List<Player>> GetPlayerChildren(long parentId);
        Task<Player> GetByIdWithUser(long id);
    }
}
