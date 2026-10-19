using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using System;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.Dto
{
    public class NotificationDto
    {
        public long Id { get; set; }
        [Required]
        [MaxLength(250, ErrorMessage = "Message cannot be more than 250 charachters")]
        public string Message { get; set; }
        public string Title { get; set; }
        public string RouteUrl { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }
        public DateTime CreateDate { get; set; }
        [Required]
        public string UserId { get; set; }
        public bool IsRead { get; set; }
       
    }
    public class SendNotificationToUsersDto
    {
        public string[] UserIds { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Route { get; set; }
    }
}
