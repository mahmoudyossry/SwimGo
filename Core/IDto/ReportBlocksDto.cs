using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class OnlineBookingBlocksDto 
    {
        public int OnlineBookingCount { get; set; }
        public double Total { get; set; }
        public double Remaining { get; set; }
        public double Paid { get; set; }
    }
}
