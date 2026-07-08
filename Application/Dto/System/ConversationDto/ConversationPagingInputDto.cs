using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class ConversationPagingInputDto : PagingInputDto, IConversationPagingInputDto
    {
        public long? ConversationId { get; set; }
    }
}
