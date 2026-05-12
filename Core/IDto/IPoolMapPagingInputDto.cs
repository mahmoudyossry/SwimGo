using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface IPoolMapPagingInputDto
    {
        long? ClubId { get; set; }
        public long? CoachId { get; set; }
        public DateTime CourseDateTime { get; set; }
        public bool IsCoachView { get; set; }
    }
}
