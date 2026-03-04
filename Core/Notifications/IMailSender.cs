using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Notifications
{
    public interface IMailSender
    {
        Task SendMailAsync(string userId, string subject, string body,string? url=null);
    }
}
