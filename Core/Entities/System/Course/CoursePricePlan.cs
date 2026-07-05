using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class CoursePricePlan : Entity
    {
        public long CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }
        public int SessionCount { get; set; }
        public bool IsDefaultPlan { get; set; }
        public decimal Price { get; set; }
    }
}
