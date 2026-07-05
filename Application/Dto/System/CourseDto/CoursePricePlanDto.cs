

using SwimGo.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CoursePricePlanDto : EntityDto
    {
        public long CourseId { get; set; }
        public int SessionCount { get; set; }
        public decimal Price { get; set; }
        public bool IsDefaultPlan { get; set; }
    }
}
