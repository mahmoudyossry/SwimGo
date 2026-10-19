using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;


namespace SwimGo.API.Controllers
{
    //[AppAuthorize]
    [Route("api/[controller]")]
    [ApiController]
    //[InputValidationActionFilter]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;

        public UserController(IUserService _userService)
        {
            userService = _userService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User")]
        public async Task<PagingResultDto<UserAllDto>> GetAll([FromQuery] UserPagingInputDto pagingInputDto)
        {
            return await userService.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User")]
        public async Task<UserAllDto[]> GetAllInPermission(string permission)
        {
            return await userService.GetUsersPermission(permission);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User")]
        public async Task<UserDto> Get(string id)
        {
            return await userService.GetById(id);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User.Create")]
        public async Task<ActionResult<UserDto>> Create([FromBody] UserDto input)
        {
            return await userService.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User.Update")]
        public async Task Update([FromBody] UserUpdateDto input)
        {
            await userService.Update(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User.GeneratePassword")]
        public async Task<string> GenerateUserPassword(string userId)
        {
            return await userService.GenerateUserPassword(userId);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User.Delete")]
        public async Task Delete(string id)
        {
            await userService.Delete(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<bool> ResetPassword([FromBody] ResetPasswordDto input)
        {
            return await userService.ResetPassword(input);
        }

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        ////[AppAuthorize(Permissions = "User.ForgetPassword")]
        //public async Task ForgetPassword( string input)
        //{
        //    await userService.ForgetPassword(input);
        //}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task UpdateDeviceToken(string deviceToken)
        {
            await userService.UpdateDeviceToken(deviceToken);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User.Stop")]
        public async Task StopUser(string userId)
        {
            await userService.StopUser(userId);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "User.Active")]
        public async Task ActiveUser(string userId)
        {
            await userService.ActiveUser(userId);
        }
    }
}
