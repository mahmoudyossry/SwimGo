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
    public class ClubCourseDays:Entity
    {
        public string Name { get; set; }
        public List<DayOfWeek> Days { get; set; }
        public long ClubId { get; set; }
        public Club Club { get; set; }
    }
}
