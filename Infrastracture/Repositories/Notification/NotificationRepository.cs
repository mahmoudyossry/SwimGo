using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
namespace SwimGo.Infrastructure.Repositories
{
    public class NotificationRepository:Repository<Notification>, INotificationRepository
    {
        private readonly DbSet<Notification> dbSet;
        private readonly GlobalInfo globalInfo;

        public NotificationRepository(SwimGoContext _econtext,GlobalInfo globalInfo):base(_econtext)
        {
            dbSet = context.Set<Notification>();
            this.globalInfo = globalInfo;
        }

        public async Task<Tuple<ICollection<Notification>, int,int>>  GetAllAsync(INotificationPagingInputDto notificationPagingInputDto)
        {
            
            var query = dbSet.AsQueryable();

            query = query.Where(x => x.UserId == globalInfo.UserId);

            var order = query.OrderBy("CreateDate" + " " + "Desc");

            var page = order.Skip((notificationPagingInputDto.PageNumber * notificationPagingInputDto.PageSize) - notificationPagingInputDto.PageSize).Take(notificationPagingInputDto.PageSize);

            var total = await query.CountAsync();
            var totalUnRead =await query.CountAsync(a => !a.IsRead);

            return new Tuple<ICollection<Notification>, int,int>(await page.ToListAsync(), total, totalUnRead);
        }

        public async Task<ICollection<Notification>> GetAllNotRead()
        {
            var userNotifications=await dbSet.Where(n=>!n.IsRead&&n.UserId== globalInfo.UserId).ToListAsync();
            return userNotifications;
        }
        public async Task<Notification[]> GetAllPenddingAsync()
        {

            var query = dbSet.AsQueryable();

            query = query.Where(x => x.UserId == globalInfo.UserId&&x.IsPendding);

            var order = query.OrderBy("CreateDate" + " " + "Desc");
            var total = await query.CountAsync();
            

            return await order.ToArrayAsync();
        }
    }
}
