using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class ConversationMessageDto : EntityDto
    {
        public DateTime SentAt { get; set; }
        public string Message { get; set; }
        public long ConversationId { get; set; }
        public string SenderUserId { get; set; }
        public bool IsFromClub { get; set; }
        public string SenderUserName { get; set; }
        public string SenderUserPhone { get; set; }
        public long ClubId { get; set; }
    }
}
