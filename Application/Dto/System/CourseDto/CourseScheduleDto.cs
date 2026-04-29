

using SwimGo.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CourseScheduleDto : EntityDto
    {
        public long CourseId { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int LaneId { get; set; }
    }
}
