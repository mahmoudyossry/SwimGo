using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;

namespace SwimGo.API.Controllers
{
    //[AppAuthorize]
    [Route("api/[controller]")]
    [ApiController]
    [InputValidationActionFilter]
    public class FileController : ControllerBase
    {
        private readonly IFileService fileService;

        public FileController(IFileService _userService)
        {
            fileService = _userService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        //[AppAuthorize]
        public async Task<ActionResult<string>> UploadFileAsync( IFormFile input)
        {
            return await fileService.UploadFile(input);
        }

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //[AppAuthorize]
        //public ActionResult<List<string>> UploadFiles([FromBody] List<IFormFile> input)
        //{
        //    return fileService.UploadFiles(input);
        //}
    }
}
