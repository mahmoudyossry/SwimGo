using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum SubscriptionStatusEnum : int
    {
        Active = 1,
        Completed = 2,
        Cancelled = 3,
        Upcoming = 4,
    }
}
