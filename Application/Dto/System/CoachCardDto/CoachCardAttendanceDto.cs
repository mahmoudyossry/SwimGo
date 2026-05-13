using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class CoachCardAttendanceDto : EntityDto
    {
        public long CoachCardId { get; set; }
        public int UsingSessionCount { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUserName { get; set; }
        public string Note { get; set; }
    }
}
