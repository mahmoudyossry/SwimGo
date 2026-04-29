using SwimGo.Core.Entities;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<Core.Repositories.Base.PagedResult<Course>> GetAllAsync(ICoursePagingInputDto pagingInputDto);
        Task<Course> GetWithChildrenAsync(long id);
        Task<Course> GetWithChildrenForValidationAsync(long id);
        Task<List<LaneCapacityDto>> GetReservedCapacity(long clubId,DateTime? courseStartDate, DayOfWeek day, TimeSpan slotFrom, TimeSpan slotTo);
    }
}
