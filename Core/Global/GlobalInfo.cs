using SwimGo.Core.Global.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global
{
    public class GlobalInfo
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
        public long? AccountUserId { get; set; }
        public UserTypeEnum Type { get; set; } //manager , staff , player
        public static string lang { get; set; }
        public List<long> AssignedClubs { get; set; }

        public void SetValues( string UserName, string UserId,string lang, UserTypeEnum type,List<long> clubs , long ? accountUserId)
        {
            this.UserName = UserName;
            this.UserId = UserId;
            GlobalInfo.lang = lang;
            this.Type = type;
            AssignedClubs = clubs;
            this.AccountUserId = accountUserId;
        }
    }
}
