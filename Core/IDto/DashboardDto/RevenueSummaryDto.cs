using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class RevenueSummaryDto
    {
        public int TotalSubscriptions { get; set; }

        public decimal TotalAmounts { get; set; }

        public decimal TotalDiscounts { get; set; }
    }
}
