using System.ComponentModel.DataAnnotations;

namespace SwimGo.Application.Dto
{
    public class UserClubDto : EntityDto
    {
        public string UserId { get; set; }
        public long ClubId { get; set; }
        public string ClubName { get; set; }
    }
}
