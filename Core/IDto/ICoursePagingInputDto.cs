using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface ICoursePagingInputDto:IPagingInputDto
    {
        public long? CoachId { get; set; }
        public int? Level { get; set; }
        public int? AgeGroup { get; set; }
        public int? Gender { get; set; }
        public List<int> CourseDays { get; set; }
    }
}
