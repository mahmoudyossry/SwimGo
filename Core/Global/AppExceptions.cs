using SwimGo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global
{
    public static class AppExceptions
    {
        public static IDictionary<int, string> ExceptionMessages = new Dictionary<int, string>()
        {
            {1, "Record Not Existed"},
            {2, "Model is not valid"},
            {3, "Not Authorized" },
            {4, "A property called {0} can't be accessed for type {1}." },
            {5, "Username or password incorrect!"},
            {6, "Cannot delete the user" },
            {7, "Record is already existed!" },
            {8, "Record creation failed! Please check the record details and try again." },
            {9, "Record update failed! Please check the record details and try again." },
            {10, "Record delete failed!" },
            {11, "Record name already existed" },
            {12, "Record email already existed" },
            {13, "Tenancy name already existed" },
            {14, "Tenant expected!" },
            {15, "Tenant cannot be zero!" },
            {16, "Attachments Required" },
            {17, "Could Not Move Files" },
            {18, "Mapper Issue" },
            {19, "InCorrect File Length" },
            {20, "Slot Not Available" },
            {21, "Slot Not Available for fixed, check without fixed" },
            {22, "Manager Not Found" },
            {23, "Unsupported Type" },
            {24, "file size must be less than 10 mb" },
            {25, "Invalid Amount" },
            {26, "Record Already Approved" },
            {27, "Record Already Rejected" },
            {28, "Not Enough Balance" },
            {29, "Comment Already Exist" },
            {30, "Fixed Hour Fees has Changed" },
            {31, "Invalid Slot Date" },
            {32, "Invalid Working Hours" },
            {33, "System Fees has Changed" },
            {34, "Process Number Already Used" },
            {35, "Invalid Slot Duration" },
            {36, "Invalid Discount" },
            {37, "Invalid Total Amount" },
            {38, "Invalid Paid Amount" },
            {39, "Inactive Court" },
            {40, "Expired Subscription Renew only " },
            {41, "Invalid Subcription Date " },
            {42, "you must pay All Remain Amount first" },
            {43, "Phone Already Exist" },
            {44, "Expired PromoCode" },
            {45, "Club Required" },
            {46, "Qualified teams count must be a power of two." },
            {47, "Already joined a team in this tournament" },
            {48, "All groups matches must be completed before proceeding." },
            {49, "Invalid Groups Count" },
            {50, "Exceed Tournament Teams Number" },
            {51, "Cannot add day off. Sessions already exist for this day" },

        };
    }
}
