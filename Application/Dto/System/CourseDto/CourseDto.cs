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
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? SessionCount { get; set; }
        public bool IsActive { get; set; }
        public int Level { get; set; }
        public int AgeGroup { get; set; }
        public int Gender { get; set; }
        public int MinAllowedSessionCount { get; set; }
        public int MaxPlayersPerSlot { get; set; }
    }
}
