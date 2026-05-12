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
    
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService service;

        public SubscriptionController(ISubscriptionService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingResultDto<SubscriptionDto>> GetAll([FromQuery] SubscriptionPagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Subscription")]
        public async Task<SubscriptionDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Subscription.Create")]
        public async Task<ActionResult<SubscriptionDto>> Create([FromBody] SubscriptionDto input)
        {
            return await service.Create(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Subscription.TransferCourse")]
        public async Task<ActionResult<bool>> TransferCourse([FromBody] TransferSubscriptionDto input)
        {
            return await service.TransferCourse(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Subscription.TakeAttendance")]
        public async Task<ActionResult<bool>> TakeAttendance([FromBody] List<AttendanceSubscriptionDto> input)
        {
            return await service.TakeAttendance(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Subscription.PayRemain")]
        public async Task<ActionResult<bool>> PayRemain([FromBody] PaymentDto input)
        {
            return await service.PayRemain(input);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Subscription.Cancel")]
        public async Task<ActionResult<bool>> CancelSubscription([FromBody] PaymentDto input)
        {
            return await service.CancelSubscription(input);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task IsDateHasSessions(long clubId, long?courseId, DateTime date, bool isWeekly)
        {
            await service.IsDateHasSessions(clubId,courseId, date, isWeekly);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<List<SubscriptionSessionDto>> GenerateSessions(SubscriptionDto subscription)
        {
            return await service.GenerateSessions(subscription);
        }

    }
}
