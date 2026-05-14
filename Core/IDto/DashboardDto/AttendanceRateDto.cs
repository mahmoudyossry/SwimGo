using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class AttendanceRateDto
    {
        public int AttendedCount { get; set; }
        
        public int AbsentCount { get; set; }

        public int TotalSessionsCount { get; set; }

        public decimal AttendanceRate { get; set; }
    }
}
