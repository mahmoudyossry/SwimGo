using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class CoachCard : AuditEntity
    {
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public long? CoachId { get; set; }
        [ForeignKey("CoachId")]
        public Coach Coach { get; set; }
        public string CoachName { get; set; }
        public string CoachPhone { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public long CourseTypeId { get; set; }
        [ForeignKey("CourseTypeId")]
        public CourseType CourseType { get; set; }
        public int TotalSessions { get; set; }
        public int RemainingSessions { get; set; }
        public decimal Paid { get; set; }
        public decimal Discount { get; set; }
        public decimal Remaining { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public ICollection<CoachCardAttendance> CoachCardAttendances { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
