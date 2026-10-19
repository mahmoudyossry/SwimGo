using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Global;
using SwimGo.Core.IDto;

namespace SwimGo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class CourseController : ControllerBase
    {
        private readonly ICourseService service;

        public CourseController(ICourseService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingResultDto<CourseDto>> GetAll([FromQuery] CoursePagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PoolMapResultDto> GetAllForPoolMap([FromQuery] PoolMapPagingInputDto pagingInputDto)
        {
            return await service.GetAllForPoolMap(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Course")]
        public async Task<CourseDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Course")]
        public async Task<CourseDto> GetWithActiveSubscriptions(long id, DateTime courseDateTime)
        {
            return await service.GetWithActiveSubscriptions(id, courseDateTime);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Course.Create")]
        public async Task<ActionResult<CourseDto>> Create([FromBody] CourseDto input)
        {
            return await service.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Course.Update")]
        public async Task Update([FromBody] CourseDto input)
        {
            await service.Update(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<List<LaneCapacityDto>> GetReservedCapacity(long clubId, DateTime? courseStartDate, DayOfWeek day, TimeSpan slotFrom, TimeSpan slotTo)
        {
            return await service.GetReservedCapacity(clubId,courseStartDate,day,slotFrom,slotTo);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task NotifyAllInCourse(long courseId, string title, string body, string route)
        {
            await service.NotifyAllInCourse(courseId, title, body, route);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Course.Delete")]
        public async Task Delete(long id)
        {
            await service.Delete(id);
        }

    }
}
