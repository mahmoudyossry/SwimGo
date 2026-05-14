using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Global;
using Microsoft.AspNetCore.Mvc;

namespace SwimGo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RentLaneController : ControllerBase
    {
        private readonly IRentLaneService service;

        public RentLaneController(IRentLaneService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingResultDto<RentLaneDto>> GetAll([FromQuery]PagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "RentLane")]
        public async Task<RentLaneDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "RentLane.Create")]
        public async Task<ActionResult<RentLaneDto>> Create([FromBody] RentLaneDto input)
        {
            return await service.Create(input);
        }

    }
}
