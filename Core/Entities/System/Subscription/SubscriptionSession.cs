using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class SubscriptionSession : Entity
    {
        public long SubscriptionId { get; set; }
        [ForeignKey("SubscriptionId")]
        public Subscription Subscription { get; set; }
        public long PlayerId { get; set; }
        [ForeignKey("PlayerId")]
        public Player Player { get; set; }
        public DateTime SessionDate { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public AttendanceStatusEnum AttendanceStatus { get; set; }
        public DateTime? AttendanceMarkedAt { get; set; }
        public string AttendanceById { get; set; }
        public IApplicationUser AttendanceBy { get; set; }
        public string Note { get; set; }
    }
}
