using SwimGo.Application.Dto;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections;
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
        Task SentNotificationByUserId(string userId, string title, string body, string route = "/home");
        Task SendPushNotificationAsync(string userId, string token, string title, string body, string route = "/home");
        void QueuePushNotification(string userId, string token, string title, string body, string route = "/home");
        void QueuePushNotificationByUserId(string userId, string title, string body, string route = "/home");
        void QueuePushNotificationByUsersId(string[] usersId, string title, string body, string route = "/home");
        Task SetAsRead(long notificationId);
        Task SetAllAsRead();
        //Task SentToUser(string message, string userId, NotificationTypeEnum notificationType, string infoId="",string infoDesc="");
        Task SentToUsers(string message, string[] userId, NotificationTypeEnum notificationType, string infoId = "", string infoDesc = "");
        Task SentToPermission(string title, string body, string permission, NotificationTypeEnum notificationType, long? clubId, string? infoId, string? infoDesc, string? route);
        Task SendPushNotificationAll(string title, string body, string route = "/home");
        void SendPushNotificationAllBackground(string title, string body, string route = "/home");
    }

}
