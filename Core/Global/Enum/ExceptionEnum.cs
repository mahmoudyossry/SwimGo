using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Global
{
    public enum ExceptionEnum
    {
        RecordNotExist = 1,
        ModelNotValid = 2,
        NotAuthorized = 3,
        PropertyNotAccess = 4,
        WrongCredentials = 5,
        RecordCannotBeDelete = 6,
        RecordAlreadyExist = 7,
        RecordCreationFailed = 8,
        RecordUpdateFailed = 9,
        RecordDeleteFailed = 10,
        RecordNameAlreadyExist = 11,
        RecordEmailAlreadyExist = 12,
        TenancyNameAlreadyExist = 13,
        TenantExpected = 14,
        TenantNotZero = 15,
        AttachmentsRequired = 16,
        CouldNotMoveFiles = 17,
        MapperIssue = 18,
        InCorrectFileLength = 19,
        NotAvailableSlot = 20,
        NotAvailableFixedSlot = 21,
        ManagerNotFound = 22,
        UnsupportedType = 23,
        FileSizeExeed = 24,
        InvalidAmount = 25,
        RecordAlreadyApproved = 26,
        RecordAlreadyRejected = 27,

        InvalidSlotDate = 28,
        InvalidWorkingHours = 29,

        InvalidDiscount = 30,
        InvalidTotalAmount = 31,
        InvalidPaidAmount = 32,

        InvalidSubcriptionDate = 33,
        PayAllRemainAmount = 34,
        PhoneAlreadyExist = 35,
        ClubRequired = 36,

        SubscriptionScheduleRequired = 37,
        SessionOutsideSubscriptionPeriod = 38,
        InvalidSessionTime = 39,
        ClubHasDayOff = 40,
        CourseHasDayOff = 41,
        InvalidSessionsCount = 42,
        CourseNotExist = 43,
        InvalidSubscriptionSchedule = 44,
        InvalidCourseScheduleSession = 45,
        CoursePricePlanNotFound = 46,
        OverlappingSubscription = 47,
        DayAlreadyHasSessions = 48,
        InvalidSlotDuration = 49,
        PlayerAlreadyExist = 50,
        ParentAlreadyExist = 51,
    }
}
