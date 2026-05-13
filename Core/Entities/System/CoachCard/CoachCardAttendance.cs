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
    public class CoachCardAttendance : AuditEntity
    {
        public long CoachCardId { get; set; }
        [ForeignKey("CoachCardId")]
        public CoachCard CoachCard { get; set; }
        public int UsingSessionCount { get; set; }
        public string Note { get; set; }

    }
}
