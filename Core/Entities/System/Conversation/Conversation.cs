using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Conversation : FullAuditEntity
    {
        public string SenderUserId { get; set; }
        public IApplicationUser SenderUser { get; set; }
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public DateTime LastMessageAt { get; set; }
        public string LastMessage { get; set; }
        public bool IsLastMessageFromClub { get; set; }
        public bool IsLastMessageOpened { get; set; }
        public ICollection<ConversationMessage> Messages { get; set; }
    }
}
