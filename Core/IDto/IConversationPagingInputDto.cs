using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface IConversationPagingInputDto : IPagingInputDto
    {
        public long? ConversationId { get; set; }

    }
}
