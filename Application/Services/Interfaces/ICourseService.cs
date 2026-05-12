using Microsoft.AspNetCore.Identity;
using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.IDto;

namespace SwimGo.Application.Services.Interfaces
{
    public interface ICourseService : IService<Course,CourseDto,CourseDto>
    {
        Task<PagingResultDto<CourseDto>> GetAll(CoursePagingInputDto pagingInputDto);
        Task<PagingResultDto<CourseDto>> GetAllForPoolMap(PoolMapPagingInputDto pagingInputDto);
        Task<CourseDto> GetWithActiveSubscriptions(long id, DateTime courseDateTime);
        Task<List<LaneCapacityDto>> GetReservedCapacity(long clubId, DateTime? courseStartDate, DayOfWeek day, TimeSpan slotFrom, TimeSpan slotTo);
    }
}
