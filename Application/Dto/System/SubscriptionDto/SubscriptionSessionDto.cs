

using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class SubscriptionSessionDto : EntityDto
    {
        public long SubscriptionId { get; set; }
        public long PlayerId { get; set; }
        public DateOnly SessionDate { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public AttendanceStatusEnum AttendanceStatus { get; set; }
        public DateTime? AttendanceMarkedAt { get; set; }
        public string AttendanceById { get; set; }
        public string AttendanceByName { get; set; }
        public string Note { get; set; }
    }
}
