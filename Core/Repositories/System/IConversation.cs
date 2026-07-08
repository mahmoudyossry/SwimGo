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
    public interface IConversationRepository : IRepository<Conversation>
    {
        Task<PagedResult<Conversation>> GetAllAsync(IConversationPagingInputDto pagingInputDto);
        Task<PagedResult<ConversationMessage>> GetAllMessagesAsync(IConversationPagingInputDto pagingInputDto);
        Task<Conversation> GetWithChildrenAsync(long id);
        Task<Conversation> GetWithSenderAndClub(string senderId, long clubId);
        Task<ConversationMessage> AddMessageAsync(ConversationMessage entity);
    }
}
