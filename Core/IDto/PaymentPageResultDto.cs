using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Repositories.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class PaymentPageResult<T>
    {
        public int Total { get; set; }
        public IList<T>? Result { get; set; }
        public decimal TotalInput { get; set; }
        public decimal TotalOutput { get; set; }
        public decimal TotalCash { get; set; }
        public decimal TotalVisa { get; set; }
    }
}
