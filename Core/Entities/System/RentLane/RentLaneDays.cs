using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class RentLaneDay : Entity
    {
        public long RentLaneId { get; set; }
        [ForeignKey("RentLaneId")]
        public RentLane RentLane { get; set; }
        public int DayOfWeek { get; set; }
        public int LaneNumber { get; set; }
    }
}
