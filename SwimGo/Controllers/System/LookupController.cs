using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Helper;
using SwimGo.Core.IDto;

namespace SwimGo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService service;
        private readonly IHangFireService hangFireService;

        public LookupController(ILookupService service,IHangFireService hangFireService)
        {
            this.service = service;
            this.hangFireService = hangFireService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task UpdateCoursesEndDate()
        {
            await hangFireService.UpdateCoursesEndDate();
        }
    }
}
