using SwimGo.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Notifications
{
    public interface INotification
    {
        Task<bool> Send(NotificationDto notificationDto);
    }
}
