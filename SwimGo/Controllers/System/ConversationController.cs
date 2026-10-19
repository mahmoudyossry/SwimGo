using Microsoft.AspNetCore.Mvc;
using SwimGo.Application.Dto;
using SwimGo.Application.Filters;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Global;
using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;

namespace SwimGo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class ConversationController : ControllerBase
    {
        private readonly IConversationService service;

        public ConversationController(IConversationService service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Conversation")]
        public async Task<PagedResult<ConversationDto>> GetAll([FromQuery] ConversationPagingInputDto pagingInputDto)
        {
            return await service.GetAll(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Conversation")]
        public async Task<PagedResult<ConversationMessageDto>> GetAllMessages([FromQuery] ConversationPagingInputDto pagingInputDto)
        {
            return await service.GetAllMessages(pagingInputDto);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Conversation")]
        public async Task<ConversationDto> GetById(long id)
        {
            return await service.GetById(id);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Conversation.SendMessage")]
        public async Task SendMessage([FromBody] ConversationMessageDto input)
        {
            await service.SendMessage(input);
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task SetAsRead(long conversationId)
        {
            await service.SetAsRead(conversationId);
        }

    }
}
