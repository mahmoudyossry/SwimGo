using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class DashboardInputDto
    {
        public long? ClubId { get; set; }
        public DateOnly DateFrom { get; set; }
    }
}
