using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Middlewares;
using SwimGo.Application.Services;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Global;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.ComponentModel.DataAnnotations.Schema;
using SwimGo.Core;
using System.Web;
using static System.Net.WebRequestMethods;

namespace SwimGo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly IAuthenticateService authenticateService;
        private readonly IUserService userService;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly AppSettingsConfiguration appSettings;

        public AuthenticateController(
            IAuthenticateService authenticateService,
            IUserService userService,
            SignInManager<ApplicationUser> signInManager
            , AppSettingsConfiguration appSettings

            )
        {
            this.authenticateService = authenticateService;
            this.userService = userService;
            this.signInManager = signInManager;
            this.appSettings = appSettings;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto model)
        {
            return Ok (await authenticateService.Login(model));
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<TokenDto>> AppLogin([FromBody] LoginDto model)
        {
            return new JsonResult(await authenticateService.AppLogin(model));
        }



        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<SessionDto> GetUserSession()
        {
            return await userService.GetUserSession();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<bool> TaskConfirmForgetPassword([FromBody] ForgetPasswordDto input)
        {
            return await userService.ConfirmForgetPassword(input);
        }
    }
}
