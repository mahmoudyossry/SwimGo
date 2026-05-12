using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface ISubscriptionPagingInputDto:IPagingInputDto
    {
        public long? CourseId { get; set; }
        public long? PlayerId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Status { get; set; }
        public bool? IsRenew { get; set; }
        public bool? HasDiscount { get; set; }
        public bool? HasRemainingAmount { get; set; }
    }
}
