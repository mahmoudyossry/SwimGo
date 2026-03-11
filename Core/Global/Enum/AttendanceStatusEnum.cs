using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum AttendanceStatusEnum : int
    {
        Upcoming = 1,
        Attended = 2,
        Absent = 3,
        CoachCancelled = 4,
        PoolCancelled = 5,
        PlayerCancelled = 6,
    }
}
