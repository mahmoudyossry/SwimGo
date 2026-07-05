using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class RentLaneDto : EntityDto
    {
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public long? CoachId { get; set; }
        public SubCoachDto Coach { get; set; }
        public string CoachName { get; set; }
        public string CoachPhone { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal Paid { get; set; }
        public decimal Discount { get; set; }
        public decimal Remaining { get; set; }
        public decimal Total { get; set; }
        public long CourseTypeId { get; set; }
        public string CourseTypeName { get; set; }
        public ICollection<RentLaneDayDto> RentLaneDays { get; set; }
        public ICollection<PaymentDto> Payments { get; set; }
    }
}
