using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Dto;
using SwimGo.Core.Notifications;
using SwimGo.Application.Services;

namespace SwimGo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService service;
        private readonly INotification notification;

        public NotificationController(INotificationService service, INotification notification)
        {
            this.service = service;
            this.notification = notification;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingNotificationResultDto<NotificationDto>> GetAll([FromQuery] NotificationPagingInputDto notificationPagingInputDto)
        {
            return await service.GetAll(notificationPagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<NotificationDto[]> GetAllPendding()
        {
            return await service.GetAllPendding();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task SendNotification(string userId,string device, string title,string body, string route)
        {
            await service.SendPushNotificationAsync(userId,device, title,body,route);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task SendNotificationToUser(string userId, string title,string body, string route)
        {
            await service.SentNotificationByUserId(userId, title,body,route);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public void SendNotificationToUsers([FromBody] SendNotificationToUsersDto input)
        {
             service.QueuePushNotificationByUsersId(input.UserIds,
        input.Title,
        input.Body,
        input.Route);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task SetAllAsRead()
        {
            await service.SetAllAsRead();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task SetAsRead(long notificationId)
        {
            await service.SetAsRead(notificationId);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task SendPushNotificationAsync(string token, string title, string body,string route)
        {
            await service.SendPushNotificationAsync(token, title, body,route);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public void SendPushNotificationAllBackground( string title, string body,string route)
        {
             service.SendPushNotificationAllBackground( title, body,route);
        }
    }
}
