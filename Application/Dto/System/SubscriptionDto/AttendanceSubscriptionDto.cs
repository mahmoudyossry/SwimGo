using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class AttendanceSubscriptionDto
    {
        public long SessionId { get; set; }
        public string Note { get; set; }
    }
}
