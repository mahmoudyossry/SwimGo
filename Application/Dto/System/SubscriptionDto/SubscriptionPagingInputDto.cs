using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.IDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class SubscriptionPagingInputDto : PagingInputDto, ISubscriptionPagingInputDto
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
