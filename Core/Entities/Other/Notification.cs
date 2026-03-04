using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Notification: AuditEntity
    {
        [Required]
        [MaxLength(250)]
        public string Message { get; set; }
        public string Title { get; set; }
        public string ImgUrl { get; set; }
        public string InfoId { get; set; }
        public string InfoDesc { get; set; }
        public string RouteUrl { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }

        [Required]
        public string UserId { get; set; }
        public bool IsRead { get; set; }
        public bool IsPendding { get; set; }
      
    }
}
