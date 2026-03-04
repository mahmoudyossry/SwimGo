using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum TournamentFormatEnum
    {
        [DescriptionCustom("League", " دورى ")]
        League = 0,

        [DescriptionCustom("Tournament", "بطولة")]
        GroupsAndKnockout = 1,

        [DescriptionCustom("Cup", "كأس")]
        Knockout = 2
    }
}
