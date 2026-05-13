using SwimGo.Core.Entities;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface ICoachCardRepository : IRepository<CoachCard>
    {
        Task<CoachCard> GetWithChildrenAsync(long id);
    }
}
