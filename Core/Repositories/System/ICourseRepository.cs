using SwimGo.Core.Entities;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
namespace SwimGo.Core.Repositories
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<PagedResult<Course>> GetAllAsync(ICoursePagingInputDto pagingInputDto);
        Task<PagedResult<Course>> GetAllForPoolMap(IPoolMapPagingInputDto pagingInputDto);
        Task<Course> GetWithChildrenAsync(long id);
        Task<Course> GetWithChildrenForValidationAsync(long id);
        Task<Course> GetWithActiveSubscriptions(long id, DateTime courseDateTime);
        Task<List<Course>> GetCoursesForUpdateEndDate(DateTime date , int pitchSize);
        Task<List<LaneCapacityDto>> GetReservedCapacity(long clubId,DateTime? courseStartDate, DayOfWeek day, TimeSpan slotFrom, TimeSpan slotTo);
    }
}
