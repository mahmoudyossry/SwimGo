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
    public class Payment : FullAuditEntity
    {
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public long? SubscriptionId { get; set; }
        [ForeignKey("SubscriptionId")]
        public Subscription Subscription { get; set; }
        public long? CoachCardId { get; set; }
        [ForeignKey("CoachCardId")]
        public CoachCard CoachCard { get; set; }
        public long? RentLaneId { get; set; }
        [ForeignKey("RentLaneId")]
        public RentLane RentLane { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethodEnum PaymentMethod { get; set; }
        public string Notes { get; set; }
        public bool IsExpense { get; set; }
        public long CourseTypeId { get; set; }
        [ForeignKey("CourseTypeId")]
        public CourseType CourseType { get; set; }
    }
}
