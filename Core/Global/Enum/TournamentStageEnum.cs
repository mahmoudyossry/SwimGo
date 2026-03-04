using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum TournamentStageEnum
    {
        [DescriptionCustom("Waiting Teams", "لم تبدأ")]
        Draft = 0,

        [DescriptionCustom("Groups Stage", "مرحلة المجموعات")]
        Groups = 1,

        [DescriptionCustom("Knockout Stage", "مرحلة خروج المغلوب")]
        Knockout = 2,

        [DescriptionCustom("Round of 32", "دور الـ 32")]
        RoundOf32 = 3,

        [DescriptionCustom("Round of 16", "دور الـ 16")]
        RoundOf16 = 4,

        [DescriptionCustom("Quarter Final", "ربع النهائي")]
        QuarterFinal = 5,

        [DescriptionCustom("Semi Final", "نصف النهائي")]
        SemiFinal = 6,

        [DescriptionCustom("Final", "النهائي")]
        Final = 7,

        [DescriptionCustom("Completed", "مكتمل")]
        Completed = 8
    }
}
