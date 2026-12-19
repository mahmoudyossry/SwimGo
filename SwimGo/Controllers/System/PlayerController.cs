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
    
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService service;

        public PlayerController(IPlayerService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingResultDto<PlayerDto>> GetAll([FromQuery]PagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PlayerDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PlayerDto> GetPlayerClubs(long id)
        {
            return await service.GetPlayerClubs(id);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ParentDto> GetParentByPhone(string phone)
        {
            return await service.GetParentByPhone(phone);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Player.Create")]
        public async Task<ActionResult<ParentDto>> CreateParent([FromBody] ParentDto input)
        {
            return await service.CreateParent(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PlayerDto> GetPlayerByPhone(string phone)
        {
            return await service.GetPlayerByPhone(phone);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Player.Create")]
        public async Task<ActionResult<PlayerDto>> Create([FromBody] PlayerCreateDto input)
        {
            return await service.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Player.Update")]
        public async Task Update([FromBody] PlayerDto input)
        {
            await service.Update(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<bool> IsPhoneExists(long clubId, string phone)
        {
            return await service.IsPhoneExists(clubId,phone);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task NotifyPlayer(long playerId, string title , string body, string route)
        {
            await service.NotifyPlayer(playerId, title, body, route);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<bool> UpgradeLevel([FromBody]ChangeSkillLevelDto input)
        {
            return await service.UpgradeLevel(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<List<PlayerDto>> GetAllLastMonthActive(long? courseId)
        {
            return await service.GetAllLastMonthActive(courseId);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<List<PlayerDto>> GetMyChildren()
        {
            return await service.GetMyChildren();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Player.Delete")]
        public async Task Delete(long id)
        {
            await service.Delete(id);
        }

    }
}
