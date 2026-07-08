using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum UserTypeEnum :int
    {
        Admin = 1,
        SubAdmin=2,
        Manager=3,
        Staff=4,
        Player=5,
        Coach=6,
        Parent=7,
    }
}
