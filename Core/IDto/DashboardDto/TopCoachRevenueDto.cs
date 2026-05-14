using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class TopCoachRevenueDto
    {
        public long CoachId { get; set; }

        public string CoachName { get; set; } = string.Empty;

        public int SubscriptionsCount { get; set; }

        public decimal TotalAmounts { get; set; }
    }
}
