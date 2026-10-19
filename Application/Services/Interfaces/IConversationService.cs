using Microsoft.AspNetCore.Identity;
using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;

namespace SwimGo.Application.Services.Interfaces
{
    public interface IConversationService : IService<Conversation, ConversationDto,ConversationDto>
    {
        Task<PagedResult<ConversationDto>> GetAll(ConversationPagingInputDto pagingInputDto);
        Task<PagedResult<ConversationMessageDto>> GetAllMessages(ConversationPagingInputDto pagingInputDto);
        Task SendMessage(ConversationMessageDto input);
        Task SetAsRead(long conversationId);
    }
}
