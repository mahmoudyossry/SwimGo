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
    
    public class ClubController : ControllerBase
    {
        private readonly IClubService service;

        public ClubController(IClubService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingResultDto<ClubDto>> GetAll([FromQuery]PagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Club")]
        public async Task<ClubDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Club.Create")]
        public async Task<ActionResult<ClubDto>> Create([FromBody] ClubDto input)
        {
            return await service.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Club.Update")]
        public async Task Update([FromBody] ClubDto input)
        {
            await service.Update(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Club.UpdateDiscountPassword")]
        public async Task UpdateDiscountPassword(long clubId, string discountPassword, DateTime discountPasswordExpiry)
        {
            await service.UpdateDiscountPassword(clubId, discountPassword, discountPasswordExpiry);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Club.Delete")]
        public async Task Delete(long id)
        {
            await service.Delete(id);
        }

    }
}
