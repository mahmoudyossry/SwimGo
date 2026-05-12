using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class ClubDayoff:Entity
    {
        public bool IsWeekly { get; set; }
        public DayOfWeek? DayOfWeek { get; set; }
        public DateOnly? Date { get; set; }
        public string Reason { get; set; }
        public long ClubId { get; set; }
        public Club Club { get; set; }
    }
}
