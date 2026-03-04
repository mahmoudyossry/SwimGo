using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class TransactionsPaymentDto 
    {
        public double TotalAmount { get; set; }
        public double TotalOut { get; set; }
        public double TotalIn { get; set; }
        public double NewBooking { get; set; }
        public double BookingConfirmation { get; set; }
        public double BookingFixing { get; set; }
        public double AddAmount { get; set; }
        public double CancelBooking { get; set; }
        public double Discount { get; set; }
        public double Refund { get; set; }
        public double NewAcademyBooking { get; set; }
        public double AcademyConfirmation { get; set; }
        public double AddAcademyAmount { get; set; }
        public double CancelAcademyBooking { get; set; }
        public double AcademyRefund { get; set; }
        public double CancelFixing { get; set; }
        public int TransactionsCount { get; set; }
    }
}

