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
    
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService service;

        public DashboardController(IDashboardService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Dashboard")]
        public async Task<List<SubscriptionMonthCountDto>> GetLast3MonthsCount(long clubId)
        {
            return await service.GetLast3MonthsCount(clubId);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Dashboard")]
        public async Task<List<SubscriptionLevelDto>> GetGroupedByLevel([FromQuery]DashboardInputDto inputDto)
        {
            return await service.GetGroupedByLevel(inputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Dashboard")]
        public async Task<AttendanceRateDto> GetAttendanceRate([FromQuery] DashboardInputDto inputDto)
        {
            return await service.GetAttendanceRate(inputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Dashboard")]
        public async Task<List<TopCoachRevenueDto>> GetTopRevenueCoaches([FromQuery] DashboardInputDto inputDto)
        {
            return await service.GetTopRevenueCoaches(inputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Dashboard")]
        public async Task<RevenueSummaryDto> GetRevenueBlocks([FromQuery] DashboardInputDto inputDto)
        {
            return await service.GetRevenueBlocks(inputDto);
        }
    }
}
