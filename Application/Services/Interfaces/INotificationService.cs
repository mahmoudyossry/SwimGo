using SwimGo.Application.Dto;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Application.Services.Interfaces
{
    public interface INotificationService 
    {
        Task<PagingNotificationResultDto<NotificationDto>> GetAll(NotificationPagingInputDto notificationPagingInputDto);
        Task<NotificationDto[]> GetAllPendding();
        Task SendPushNotificationAsync(string token, string title, string body, string route = "/home");
        void QueuePushNotification(string token, string title, string body, string route = "/home");
        Task SetAsRead(long notificationId);
        Task SetAllAsRead();
        Task SentToUser(string message, string userId, NotificationTypeEnum notificationType, string infoId="",string infoDesc="");
        Task SentToUsers(string message, string[] userId, NotificationTypeEnum notificationType, string infoId = "", string infoDesc = "");
        Task SentToPermission(string message, string permission,NotificationTypeEnum notificationType, string infoId = "", string infoDesc = "");
        Task SendPushNotificationAll(string title, string body, string route = "/home");
        void SendPushNotificationAllBackground(string title, string body, string route = "/home");
    }

}
