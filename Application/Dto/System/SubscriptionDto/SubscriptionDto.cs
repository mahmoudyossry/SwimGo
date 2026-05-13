using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class SubscriptionDto : EntityDto
    {
        public long PlayerId { get; set; }
        public string PlayerName { get; set; }
        public long CourseId { get; set; }
        public string CourseName { get; set; }
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public long CourseTypeId { get; set; }
        public string CourseTypeName { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateTime CreateDate { get; set; }
        public int TotalSessions { get; set; }
        public decimal Paid { get; set; }
        public decimal Discount { get; set; }
        public decimal Remaining { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public bool IsRenew { get; set; }
        public bool IsCourseChanged { get; set; }
        public SubPlayerDto Player { get; set; }
        public SubCoachDto Coach { get; set; }
        public ICollection<SubscriptionScheduleDto> SubscriptionSchedule { get; set; }
        public ICollection<SubscriptionSessionDto> SubscriptionSessions { get; set; }
        public ICollection<PaymentDto> Payments { get; set; }
    }
}
