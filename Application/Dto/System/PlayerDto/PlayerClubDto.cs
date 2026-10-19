using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PlayerClubDto : EntityDto
    {
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public long PlayerId { get; set; }
    }
}
