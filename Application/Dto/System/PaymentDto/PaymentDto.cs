using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PaymentDto : EntityDto
    {
        public long SubscriptionId { get; set; }
        public long ClubId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethodEnum PaymentMethod { get; set; }
        public string Notes { get; set; }
        public long CourseTypeId { get; set; }
        public string CourseTypeName { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUserName { get; set; }
        public string CreateUser { get; set; }
        public string PlayerName { get; set; }
    }
}
