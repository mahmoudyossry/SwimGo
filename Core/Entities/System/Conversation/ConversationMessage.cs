using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class ConversationMessage : FullAuditEntity
    {
        public DateTime SentAt { get; set; }
        public string Message { get; set; }
        public long ConversationId { get; set; }
        [ForeignKey("ConversationId")]
        public Conversation Conversation { get; set; }
        public bool IsFromClub { get; set; }
        public string SenderUserId { get; set; }
        public IApplicationUser SenderUser { get; set; }
    }
}
