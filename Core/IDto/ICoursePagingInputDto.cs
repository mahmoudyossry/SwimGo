using SwimGo.Core.Global.Enum;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface ICoursePagingInputDto:IPagingInputDto
    {
        public long? CoachId { get; set; }
        public long? Level { get; set; }
        public int? AgeGroup { get; set; }
        public int? Gender { get; set; }
        public int? Type { get; set; }
        public SubscriptionStatusEnum? Status { get; set; }
        public DateTime CourseDateTime { get; set; }
        public List<int> CourseDays { get; set; }
    }
}
