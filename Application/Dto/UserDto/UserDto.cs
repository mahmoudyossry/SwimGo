using SwimGo.Core.Global.Enum;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Application.Dto
{
    public class UserDto
    {
        public string Id { get; set; }
        public string userName { get; set; }
        public string DeviceToken { get; set; }
        public string Email { get; set; }
        [MaxLength(250, ErrorMessage = "Name cannot be more than 250 charachters")]
        public string? FullName { get; set; }
        public UserTypeEnum Type { get; set; }
        public string TypeName { get; set; }
        public string ClubName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string UserRoleName { get; set; }
        public bool IsActive { get; set; }

        public ICollection<UserRoleDto> UserRoles { get; set; }
        public ICollection<UserClubDto> UserClubs { get; set; }

    }
}
