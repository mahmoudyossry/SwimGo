using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class ConversationDto : EntityDto
    {
        public string SenderUserId { get; set; }
        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public DateTime LastMessageAt { get; set; }
        public string LastMessage { get; set; }
        public bool IsLastMessageFromClub { get; set; }
        public bool IsLastMessageOpened { get; set; }
    }
}
