using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SwimGo.Core.IDto;
using SwimGo.Core.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.Notifications
{
  
    public class NotificationHub : Hub
    {
        public static List<string> ConnectedUsersIds = new List<string>();
        public override  Task OnConnectedAsync()
        {
            ConnectedUsersIds.Add(Context.UserIdentifier);
            return base.OnConnectedAsync();
        }
        
        public override Task OnDisconnectedAsync(Exception exception)
        {
            ConnectedUsersIds.Remove(Context.UserIdentifier);
            return base.OnDisconnectedAsync(exception);
        }
    }

}
