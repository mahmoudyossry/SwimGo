using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class RentLaneDayDto : EntityDto
    {
        public long RentLaneId { get; set; }
        public int DayOfWeek { get; set; }
        public int LaneNumber { get; set; }
    }
}
