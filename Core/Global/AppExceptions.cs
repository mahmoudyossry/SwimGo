using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.Entities;

namespace SwimGo.Core.Global
{
    public static class AppExceptions
    {
        public static IDictionary<int, string> ExceptionMessages = new Dictionary<int, string>()
        {
            { 1, "Record does not exist" },
            { 2, "Model is not valid" },
            { 3, "Not authorized" },
            { 4, "A property called {0} cannot be accessed for type {1}" },
            { 5, "Wrong credentials" },
            { 6, "Record cannot be deleted" },
            { 7, "Record already exists" },
            { 8, "Record creation failed" },
            { 9, "Record update failed" },
            { 10, "Record deletion failed" },
            { 11, "Record name already exists" },
            { 12, "Record email already exists" },
            { 13, "Tenancy name already exists" },
            { 14, "Tenant is required" },
            { 15, "Tenant cannot be zero" },
            { 16, "Attachments are required" },
            { 17, "Could not move files" },
            { 18, "Mapping error" },
            { 19, "Incorrect file length" },
            { 20, "Slot not available" },
            { 21, "Fixed slot is not available" },
            { 22, "Manager not found" },
            { 23, "Unsupported type" },
            { 24, "File size exceeds limit" },
            { 25, "Invalid amount" },
            { 26, "Record already approved" },
            { 27, "Record already rejected" },
            { 28, "Invalid slot date" },
            { 29, "Invalid working hours" },
            { 30, "Invalid discount" },
            { 31, "Invalid total amount" },
            { 32, "Invalid paid amount" },
            { 33, "Invalid subscription date" },
            { 34, "You must pay all remaining amount first" },
            { 35, "Phone already exists" },
            { 36, "Club is required" },
            { 37, "Subscription schedule is required" },
            { 38, "Session is outside subscription period" },
            { 39, "Invalid session time" },
            { 40, "Club has a day off" },
            { 41, "Course has a day off" },
            { 42, "Invalid sessions count" },
            { 43, "Course does not exist" },
            { 44, "Invalid subscription schedule" },
            { 45, "Invalid course schedule session" },
            { 46, "Course price plan not found" },
            { 47, "Overlapping subscription detected" },
            {48, "Cannot add day off because sessions already exist for this day"},
            {49, "Invalid slot duration"},
            {50, "Player Already Exist"},
            {51, "Parent Already Exist"},
        };
    }
}
