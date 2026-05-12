using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class ClubDto : EntityDto
    {
        public string Name { get; set; }
        [MaxLength(260)]
        public string Description { get; set; }
        public string Contact { get; set; }
        public string MainImg { get; set; }
        public string Address { get; set; }
        public string Terms { get; set; }
        public int LaneCount { get; set; }
        public int LaneCapacity { get; set; }

        [Column(TypeName = "decimal(12,9)")]
        public decimal Longitude { get; set; }

        [Column(TypeName = "decimal(12,9)")]
        public decimal Latitude { get; set; }
        public bool IsActive { get; set; }
        public bool HasDaysPackages { get; set; }
        public DateTime WorkingFrom { get; set; }
        public DateTime WorkingTo { get; set; }
        public DateTime NewMonthStartDate { get; set; }
        public float Rate { get; set; }
        public bool IsUsingDiscountPassword { get; set; }
        public string DiscountPassword { get; set; }
        public DateTime DiscountPasswordExpiry { get; set; }
        public ICollection<ClubDayoffDto> ClubDaysoff { get; set; }
        public ICollection<ClubCourseDaysDto> ClubCourseDays { get; set; }
        public ICollection<LevelDto> Levels { get; set; }
        public ICollection<AgeGroupDto> AgeGroups { get; set; }
        public ICollection<CourseTypeDto> CourseTypes { get; set; }
    }
}
