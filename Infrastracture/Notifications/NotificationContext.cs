using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SwimGo.Core.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.IDto;
using SwimGo.Core.Notifications;
using SwimGo.Core.Repositories;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.Notifications
{

    public class NotificationContext : INotification
    {
        private readonly IHubContext<NotificationHub> context;
            
        public NotificationContext(IHubContext<NotificationHub> context)
        {
            this.context = context;
        }
       
        private async Task<bool> SendNotification(NotificationDto notificationDto)
        {
            if (NotificationHub.ConnectedUsersIds.Contains(notificationDto.UserId))
            {  
                await context.Clients.User(notificationDto.UserId).SendAsync("UserMessages", notificationDto);
                return  true;
            }
            return false;
        }

        public  async Task<bool> Send(NotificationDto notificationDto)
        {
            return await SendNotification(notificationDto);
        }

      

    }
}
