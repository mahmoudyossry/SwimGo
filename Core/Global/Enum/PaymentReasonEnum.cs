using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global.Enum
{
    public enum PaymentReasonEnum : int
    {
        NewBooking = 1,
        BookingConfirmation = 2,
        BookingFixing = 3,
        AddAmount = 4,
        CancelBooking = 5,
        Discount = 6,
        Refund = 7,
        CancelFixing = 8,
        SwimGoFees=9,
        NewAcademyBooking = 10,
        AddAcademyAmount = 11,
        RefundAcademyAmount = 12,
        AcademyConfirmSlot = 13,
        AcademyCancelSlot = 14,
        AppPromoDiscount = 15,
        CourtPromoDiscount = 16,
    }
}
