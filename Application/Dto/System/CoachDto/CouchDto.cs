using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CoachDto : EntityDto
    {
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public string Notes { get; set; }
        public int Level { get; set; }
        public bool IsActive { get; set; }
        public DateTime BirthDate { get; set; }
        public string Specialization { get; set; }
        public int ExperienceYears { get; set; }
        public string ImagePath { get; set; }
        public ICollection<CourseDto> Courses { get; set; }
    }
}
