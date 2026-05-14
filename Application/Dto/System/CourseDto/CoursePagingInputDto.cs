using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CoursePagingInputDto : PagingInputDto, ICoursePagingInputDto
    {
        public long? CoachId { get; set; }
        public long? Level { get; set; }
        public int? AgeGroup { get; set; }
        public int? Gender { get; set; }
        public int? Type { get; set; }
        public List<int> CourseDays { get; set; }
        public DateTime CourseDateTime { get; set; }
        public SubscriptionStatusEnum? Status { get; set; }
    }
}
