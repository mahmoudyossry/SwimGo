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
    
    public class CoachController : ControllerBase
    {
        private readonly ICoachService service;

        public CoachController(ICoachService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingResultDto<CoachDto>> GetAll([FromQuery]PagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Coach")]
        public async Task<CoachDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Coach.Create")]
        public async Task<ActionResult<CoachDto>> Create([FromBody] CoachDto input)
        {
            return await service.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Coach.Update")]
        public async Task Update([FromBody] CoachDto input)
        {
            await service.Update(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task IsDateHasSessions(long clubId, string phone)
        {
            await service.IsPhoneExists(clubId,phone);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Coach.Delete")]
        public async Task Delete(long id)
        {
            await service.Delete(id);
        }

    }
}
