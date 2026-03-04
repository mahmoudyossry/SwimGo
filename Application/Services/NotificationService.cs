
using AutoMapper;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Hangfire;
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
            var path = Path.Combine(AppContext.BaseDirectory, "Resources", "SwimGo-f812d-firebase-adminsdk-kpuv3-79345e5c45.json");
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
        public async Task SendPushNotificationAsync(string token, string title, string body,string route="/home")
        {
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

            }

        }
        public void QueuePushNotification(string token, string title, string body, string route = "/home")
        {
            BackgroundJob.Enqueue(() => SendPushNotificationAsync(token, title, body,route));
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
        public async Task SentToUser(string message,string userId ,NotificationTypeEnum notificationType, string ?infoId, string ?infoDesc)
        {
            Core.Dto.NotificationDto notificationDto = new Core.Dto.NotificationDto()
            {
                IsRead = false,
                Message = message,
                UserId = userId,
                NotificationType = notificationType,
                InfoDesc = infoDesc,
                InfoId = infoId
            };
            var entity= mapper.Map<Notification>(notificationDto);
            entity.IsPendding=true;
            await unitOfWork.Notification.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            notificationDto.Id = entity.Id;
            notificationDto.CreateDate = entity.CreateDate;
            var IsSent = await notification.Send(notificationDto);
            if (IsSent)
            {
                entity.IsPendding = false;
                await unitOfWork.CompleteAsync();
            }
        }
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
                    InfoDesc = infoDesc,
                    InfoId=infoId,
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

        public async Task SentToPermission(string message, string permission, NotificationTypeEnum notificationType , string? infoId, string ?infoDesc)
        {
            var users = await userService.GetUsersPermission(permission);
            var usersId = users.Select(x => x.Id).ToArray();
            await SentToUsers(message, usersId, notificationType,infoId,infoDesc);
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