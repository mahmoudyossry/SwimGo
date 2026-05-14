using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PoolMapResultDto 
    {
        public List<CourseDto> Courses { get; set; }
        public List<RentLaneDto> RentLanes { get; set; }

    }
}
