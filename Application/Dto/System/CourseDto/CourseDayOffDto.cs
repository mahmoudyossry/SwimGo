

using SwimGo.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CourseDayOffDto : EntityDto
    {
        public long CourseId { get; set; }
        public DateTime Date { get; set; }
        public string Reason { get; set; }
    }
}
