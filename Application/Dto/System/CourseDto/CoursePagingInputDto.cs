using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CoursePagingInputDto : PagingInputDto, ICoursePagingInputDto
    {
        public long? CoachId { get; set; }
        public int? Level { get; set; }
        public int? AgeGroup { get; set; }
        public int? Gender { get; set; }
        public List<int> CourseDays { get; set; }
    }
}
