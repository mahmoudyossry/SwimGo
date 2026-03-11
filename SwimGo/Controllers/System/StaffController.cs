using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;


namespace SwimGo.API.Controllers
{
    [AppAuthorize]
    [Route("api/[controller]")]
    [ApiController]
    //[InputValidationActionFilter]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService StaffService;

        public StaffController(IStaffService _StaffService)
        {
            StaffService = _StaffService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff")]
        public async Task<PagingResultDto<UserAllDto>> GetAll([FromQuery] UserPagingInputDto pagingInputDto)
        {
            return await StaffService.GetAll(pagingInputDto);
        }       

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff")]
        public async Task<UserDto> Get(string id)
        {
            //throw new Exception("Test exception");
            return await StaffService.GetById(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff.Create")]
        public async Task<ActionResult<UserDto>> Create([FromBody] UserDto input)
        {
            return await StaffService.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff.Update")]
        public async Task Update([FromBody] UserUpdateDto input)
        {
            await StaffService.Update(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff.Delete")]
        public async Task Delete(string id)
        {
            await StaffService.Delete(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff.Stop")]
        public async Task StopStaff(string StaffId)
        {
            await StaffService.StopStaff(StaffId);
        }
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Staff.Active")]
        public async Task ActiveStaff(string StaffId)
        {
            await StaffService.ActiveStaff(StaffId);
        }
    }
}
