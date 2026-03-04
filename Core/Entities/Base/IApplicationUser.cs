using System;
using System.ComponentModel.DataAnnotations.Schema;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;

namespace SwimGo.Core.Entities.Base
{
	public interface IApplicationUser
	{
        public string Id { get; set; }
        public string? FullName { get; set; }
        public UserTypeEnum Type { get; set; }
        public string? ImgProfilePath { get; set; }
        public string PhoneNumber { get; set; }
        public string DeviceToken { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public bool IsActive { get; set; }
        public ICollection<UserClub> UserClubs { get; set; }
    }
}

