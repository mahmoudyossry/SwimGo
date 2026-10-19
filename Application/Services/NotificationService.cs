
using AutoMapper;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Hangfire;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json.Linq;
using SwimGo.Application.Dto;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Helper;
using SwimGo.Core.IDto;
using SwimGo.Core.Notifications;
using SwimGo.Core.Repositories;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Threading.Tasks;
using Notification = SwimGo.Core.Entities.Notification;

namespace SwimGo.Application.Services
{
    public class NotificationService :INotificationService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly INotification notification;
        private readonly IUserService userService;
        private readonly AppSettingsConfiguration settings;
        private static bool _isFirebaseInitialized = false;
        public NotificationService(IUnitOfWork unitOfWork
            , IMapper mapper
            , INotification notification 
            ,IUserService userService
            , AppSettingsConfiguration settings
            ) 
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.notification = notification;
            this.userService = userService;
            this.settings = settings;
            var path = Path.Combine(AppContext.BaseDirectory, "Resources", "swimgo-abb4d-firebase-adminsdk-fbsvc-f2bd078d79.json");
            if (!_isFirebaseInitialized)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(path)
                    .CreateScoped("https://www.googleapis.com/auth/firebase.messaging")
                });

                _isFirebaseInitialized = true;
            }
        }

        public async Task SendPushNotificationAsync(string userId, string token, string title, string body,string route="/home")
        {
            Core.Dto.NotificationDto notificationDto = new Core.Dto.NotificationDto()
            {
                IsRead = false,
                Message = body,
                Title = title,
                UserId = userId,
                RouteUrl = route,
            };
            var entity = mapper.Map<Notification>(notificationDto);
            entity.IsPendding = false;
            entity.Id = 0;
            notificationDto.Id = entity.Id;
            notificationDto.CreateDate = entity.CreateDate;
            var message = new Message
            {
                Token = token,
                Notification = new FirebaseAdmin.Messaging.Notification { Title = title, Body = body, },
                Android = new AndroidConfig { Priority = Priority.High },
                Apns = new ApnsConfig
                {
                    Headers = new Dictionary<string, string>
                    {
                        { "apns-priority", "10" }, // 10 = Immediate delivery for alert
                        { "apns-push-type", "alert" }, // required for iOS 13+
                    },
                    Aps = new Aps
                    {
                        Alert = new ApsAlert { Title = title, Body = body },
                        Sound = "default"
                    }
                },
                Data = new Dictionary<string, string>
                    {
                        { "route", route }, // this is correct
                        { "click_action", "FLUTTER_NOTIFICATION_CLICK" }, // optional but useful
                        { "tap", "true" }, // custom flag to simulate tap
                    }
            };
            try
            {
                await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }
            catch
            {
                entity.IsPendding = true;
            }
            await unitOfWork.Notification.AddAsync(entity);
            await unitOfWork.CompleteAsync();
        }
        public void QueuePushNotification(string userId, string token, string title, string body, string route = "/home")
        {
            BackgroundJob.Enqueue(() => SendPushNotificationAsync(userId, token, title, body, route));
        }

        public async Task SentNotificationByUserId(string userId, string title, string body, string route = "/home")
        {
            var user = await userService.GetById(userId);
            if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            await SendPushNotificationAsync(userId, user.DeviceToken, title, body, route);
        }
        public void QueuePushNotificationByUserId(string userId, string title, string body, string route = "/home")
        {
            BackgroundJob.Enqueue(() => SentNotificationByUserId(userId, title, body, route));
        }

        public async Task SentNotificationsByUsersId(string[] usersId, string title, string body, string route = "/home")
        {
            var users = await userService.GetByIds(usersId);
            foreach (var user in users)
            {
                await SendPushNotificationAsync(user.Id, user.DeviceToken, title, body, route);
            }
        }
        public void QueuePushNotificationByUsersId(string[] usersId, string title, string body, string route = "/home")
        {
            BackgroundJob.Enqueue(() => SentNotificationsByUsersId(usersId, title, body, route));
        }


        public void SendPushNotificationAllBackground(string title, string body, string route = "/home")
        {
            var now = EgyptDateTime.GetCurrentEgDateTime();
            var targetTime = now.Date.AddHours(15); // today at 15:00

            if (now.TimeOfDay > TimeSpan.FromHours(15))
            {
                // Schedule for next day at 15:00
                targetTime = now.Date.AddDays(1).AddHours(15);
            }

            Hangfire.BackgroundJob.Schedule<INotificationService>(
                x => x.SendPushNotificationAll(title, body, route),
                targetTime - now
            );
        }

        public async Task SetAllAsRead()
        {
            var userNotifications = await unitOfWork.Notification.GetAllNotRead();
            foreach(var userNotification in userNotifications)
            {
               userNotification.IsRead=true;
            }
            await unitOfWork.CompleteAsync();
        }
        public async Task SetAsRead(long notificationId)
        {  
          var entity = await unitOfWork.Notification.GetByIdAsync(notificationId);
          entity.IsRead = true;
          await unitOfWork.CompleteAsync();
        }
        //public async Task SentToUser(string token,string message,string userId ,NotificationTypeEnum notificationType, string ?infoId, string ?infoDesc)
        //{
        //    Core.Dto.NotificationDto notificationDto = new Core.Dto.NotificationDto()
        //    {
        //        IsRead = false,
        //        Message = message,
        //        UserId = userId,
        //        NotificationType = notificationType,
        //        InfoDesc = infoDesc,
        //        InfoId = infoId
        //    };
        //    var entity= mapper.Map<Notification>(notificationDto);
        //    entity.IsPendding=false;
        //    notificationDto.Id = entity.Id;
        //    notificationDto.CreateDate = entity.CreateDate;
        //    try
        //    {
        //        var IsSent = await SendPushNotificationAsync(notificationDto);
        //    }
        //    catch
        //    {
        //        entity.IsPendding = true;
        //    }
        //    await unitOfWork.Notification.AddAsync(entity);
        //    await unitOfWork.CompleteAsync();
        //}
        public async Task SentToUsers(string message, string[] usersIds, NotificationTypeEnum notificationType, string ?infoId, string? infoDesc)
        {
            foreach(var user in usersIds)
            {
                Core.Dto.NotificationDto notificationDto = new Core.Dto.NotificationDto()
                {
                    IsRead = false,
                    Message = message,
                    UserId = user,
                    NotificationType=notificationType,
                };
                var entity = mapper.Map<Notification>(notificationDto);
                entity.IsPendding = true;
                await unitOfWork.Notification.AddAsync(entity);
                await unitOfWork.CompleteAsync();
                notificationDto.Id = entity.Id;
                notificationDto.CreateDate= entity.CreateDate;
                var IsSent = await notification.Send(notificationDto);
                if (IsSent)
                {
                    entity.IsPendding = false;
                    
                }
            };
            await unitOfWork.CompleteAsync();
        }

        public async Task SentToPermission(string title,string body, string permission, NotificationTypeEnum notificationType , long? clubId , string? infoId, string ?infoDesc, string? route)
        {
            var users = await userService.GetUsersPermission(permission,clubId);
            var usersId = users.Select(x =>new { x.Id , x.DeviceToken}).ToArray();
            foreach (var user in usersId)
            {
                var userId = user.Id;
                var deviceToken = user.DeviceToken;

                BackgroundJob.Enqueue(() =>
                    SendPushNotificationAsync(
                        userId,
                        deviceToken,
                        title,
                        body,
                        route));
            }
        }
        public async Task<PagingNotificationResultDto<NotificationDto>> GetAll(NotificationPagingInputDto notificationPagingInputDto)
        {
            var result = await unitOfWork.Notification.GetAllAsync(notificationPagingInputDto);
            var list = mapper
                .Map<IList<NotificationDto>>(result.Item1);

            var response = new PagingNotificationResultDto<NotificationDto>
            {
                Result = list,
                TotalUnRead=result.Item3,
                Total = result.Item2
            };

            return response;
        }
        public async Task<NotificationDto[]> GetAllPendding()
        {
            var result = await unitOfWork.Notification.GetAllPenddingAsync();
            foreach (var item in result)
            {
                item.IsPendding = false;
                
            }
            await unitOfWork.CompleteAsync();
            var response = mapper
                .Map<NotificationDto[]>(result);

            return response;
        }

        public Task SendPushNotificationAll(string title, string body, string route = "/home")
        {
            throw new NotImplementedException();
        }
    }
}