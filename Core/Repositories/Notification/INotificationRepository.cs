using SwimGo.Core.Entities;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<Tuple<ICollection<Notification>, int,int>> GetAllAsync(INotificationPagingInputDto notificationPagingInputDto);

        Task<Notification[]> GetAllPenddingAsync();
        Task<ICollection<Notification>> GetAllNotRead();

    }
}
