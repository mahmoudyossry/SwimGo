using System.Collections.Generic;
using SwimGo.Core.Global.Enum;

namespace SwimGo.Application.Dto
{
    public class SessionDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public UserTypeEnum Type { get; set; }
        public bool? IsAdmin { get; set; }
        public string? ImgProfilePath { get; set; }
        public string[] Permissions { get; set; }
    }
}
