using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PaymentPagingInputDto : PagingInputDto, IPaymentPagingInputDto
    {
        public long? CourseId { get; set; }
        public long? PlayerId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Status { get; set; }
        public bool? IsExpense { get; set; }
        public long? SubscriptionId { get; set; }
    }
}
