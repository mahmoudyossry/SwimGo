using SwimGo.Core.Global.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.IDto
{
    public class LaneCapacityDto
    {
        public int LaneNumber { get; set; }
        public int ReservedCapacity { get; set; }
        public TimeSpan HourFrom { get; set; }
        public TimeSpan HourTo { get; set; }
    }
}
