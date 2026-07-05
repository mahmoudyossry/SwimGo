using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface IPaymentPagingInputDto:IPagingInputDto
    {
        public long? CourseId { get; set; }
        public long? SubscriptionId { get; set; }
        public long? PlayerId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Status { get; set; }
        public bool? IsExpense { get; set; }
    }
}
