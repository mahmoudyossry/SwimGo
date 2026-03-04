using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum TournamentTypeEnum
    {
        [DescriptionCustom("Football", " كرة قدم ")]
        Football = 1,

        [DescriptionCustom("Padel", "بادل")]
        Padel = 2,

    }
}
