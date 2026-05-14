using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CourseDto : EntityDto
    {
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public long CoachId { get; set; }
        public string CoachName { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateTime CourseDefaultHour { get; set; }
        public int? SessionCount { get; set; }
        public bool IsActive { get; set; }
        public bool IsAutoRenew { get; set; }
        public bool AutoRenewSessionBased { get; set; } // session based / end date based
        public bool CalcBestPrice { get; set; }
        public long Level { get; set; }
        public int AgeGroup { get; set; }
        public int Gender { get; set; }
        public long CourseTypeId { get; set; }
        public int MinAllowedSessionCount { get; set; }
        public int MaxPlayersPerSlot { get; set; }
        public int CurrentLaneNumber { get; set; } // For Pool Map
        public ICollection<CourseScheduleDto> CourseSchedule { get; set; }
        public ICollection<CoursePricePlanDto> CoursePricePlan { get; set; }
        public ICollection<CourseDayOffDto> CourseDaysOff { get; set; }
        public ICollection<SubscriptionDto> Subscriptions { get; set; }
    }
}
