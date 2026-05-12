using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PoolMapPagingInputDto : IPoolMapPagingInputDto
    {
        public long? ClubId { get; set; }
        public long? CoachId { get; set; }
        public DateTime CourseDateTime { get; set; }
        public bool IsCoachView { get; set; }
    }
}
