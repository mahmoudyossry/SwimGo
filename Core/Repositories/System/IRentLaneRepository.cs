using SwimGo.Core.Entities;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface IRentLaneRepository : IRepository<RentLane>
    {
        Task<RentLane> GetWithChildrenAsync(long id);
        Task<List<RentLane>> GetAllForPoolMap(long? coachId, DateTime courseDateTime);
    }
}
