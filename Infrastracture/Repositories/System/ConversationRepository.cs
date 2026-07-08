using Microsoft.EntityFrameworkCore;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using SwimGo.Infrastructure.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SwimGo.Infrastructure.Repositories
{
    public class ConversationRepository : Repository<Conversation>, IConversationRepository
    {
        private readonly DbSet<Conversation> dbSet;
        private readonly GlobalInfo globalInfo;

        public ConversationRepository(SwimGoContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<Conversation>();
            this.globalInfo = globalInfo;
        }
        public async Task<Core.Repositories.Base.PagedResult<Conversation>> GetAllAsync(IConversationPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable().AsNoTracking();
            query = query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin 
                        || globalInfo.AssignedClubs.Any(y => y == x.ClubId) || x.SenderUserId == globalInfo.UserId));

            query = query.Include(x=>x.SenderUser).Include(x=>x.Club);
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x => x.ClubId == pagingInputDto.ClubId);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x =>
                x.SenderUser.PhoneNumber.Contains(pagingInputDto.SearchTerm)
                || x.SenderUser.FullName.Contains(pagingInputDto.SearchTerm));
            }

            var order = query.OrderByDescending(x=>x.LastMessageAt);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<Conversation>
            {
                Items = await page.ToListAsync(),
                TotalCount = total 
            };
        }

        public async Task<Core.Repositories.Base.PagedResult<ConversationMessage>> GetAllMessagesAsync(IConversationPagingInputDto pagingInputDto)
        {
            var query = context.Set<ConversationMessage>().AsQueryable().AsNoTracking();
            query = query.Where(x => x.ConversationId == pagingInputDto.ConversationId);
            query = query.Include(x => x.SenderUser);
            query = query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin
                        || globalInfo.AssignedClubs.Any(y => y == x.Conversation.ClubId) || x.Conversation.SenderUserId == globalInfo.UserId));

            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.ClubId != null)
            {
                query = query.Where(x => x.Conversation.ClubId == pagingInputDto.ClubId);
            }

            if (pagingInputDto.SearchTerm != null)
            {
                query = query.Where(x =>
                x.Message.Contains(pagingInputDto.SearchTerm));
            }

            var order = query.OrderByDescending(x => x.SentAt);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Core.Repositories.Base.PagedResult<ConversationMessage>
            {
                Items = await page.ToListAsync(),
                TotalCount = total
            };
        }

        public async Task<Conversation> GetWithChildrenAsync(long id)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin 
                    || globalInfo.AssignedClubs.Any(y => y == x.ClubId) || x.SenderUserId == globalInfo.UserId)
                .Include(x=>x.Club)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        public async Task<Conversation> GetWithSenderAndClub(string senderId , long clubId)
        {
            return await dbSet
                .Where(x => globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || globalInfo.AssignedClubs.Any(y => y == x.ClubId) || x.SenderUserId == globalInfo.UserId)
                .FirstOrDefaultAsync(x => x.SenderUserId == senderId && x.ClubId == clubId && !x.IsDeleted);
        }
        public async Task<ConversationMessage> AddMessageAsync(ConversationMessage entity)
        {
            await context.Set<ConversationMessage>().AddAsync(entity);
            return entity;
        }
    }
}
