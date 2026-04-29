using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Course : FullAuditEntity
    {
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public long CoachId { get; set; }
        [ForeignKey("CoachId")]
        public Coach Coach { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? SessionCount { get; set; }
        public bool IsActive { get; set; }
        public bool CalcBestPrice { get; set; }
        public int Level { get; set; }
        public int AgeGroup { get; set; }
        public int Gender { get; set; }
        public int MinAllowedSessionCount { get; set; } = 1 ;
        public int MaxPlayersPerSlot { get; set; }
        public ICollection<CourseSchedule> CourseSchedule { get; set; }
        public ICollection<CoursePricePlan> CoursePricePlan { get; set; }
        public ICollection<CourseDayOff> CourseDaysOff { get; set; }
    }
}
