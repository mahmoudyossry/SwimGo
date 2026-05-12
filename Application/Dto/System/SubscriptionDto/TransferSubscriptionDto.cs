using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class TransferSubscriptionDto
    {
        public long SubscriptionId { get; set; }
        public long NewCourseId { get; set; }
        public DateOnly TransferFromDate { get; set; }
        public ICollection<SubscriptionScheduleDto> SubscriptionSchedule { get; set; }
        public ICollection<SubscriptionSessionDto> SubscriptionSessions { get; set; }
    }
}
