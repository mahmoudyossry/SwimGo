using SwimGo.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Subscription : FullAuditEntity
    {
        public long PlayerId { get; set; }
        [ForeignKey("PlayerId")]
        public Player Player { get; set; }
        public long CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public long CourseTypeId { get; set; }
        [ForeignKey("CourseTypeId")]
        public CourseType CourseType { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int TotalSessions { get; set; }
        public int RemainingSessions { get; set; }
        public decimal Paid { get; set; }
        public decimal Discount { get; set; }
        public decimal Remaining { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public bool IsRenew { get; set; }
        public bool IsCourseChanged { get; set; }
        public ICollection<SubscriptionSchedule> SubscriptionSchedule { get; set; }
        public ICollection<SubscriptionSession> SubscriptionSessions { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
