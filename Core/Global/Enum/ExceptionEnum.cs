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
        NotEnoughBalance = 28,
        CommentAlreadyExist = 29,
        FixedHourFeesChanged = 30,
        InvalidSlotDate = 31,
        InvalidWorkingHours = 32,
        SystemFeesChanged = 33,
        ProcessNumAlreadyUsed = 34,
        InvalidSlotDuration = 35,
        InvalidDiscount = 36,
        InvalidTotalAmount = 37,
        InvalidPaidAmount = 38,
        InactiveCourt = 39,
        UpdateNotAvalibleRenewOnly = 40,
        InvalidSubcriptionDate = 41,
        PayAllRemainAmount = 42,
        PhoneAlreadyExist = 43,
        ExpiredPromoCode = 44,
        ClubRequired = 45,
        InvalidQualifiedCount = 46,
        PlayerAlreadyJoined = 47,
        GroupMatchesMustBeCompleted = 48,
        InvalidGroupCount=49,
        ExceedTournamentTeamsNumber=50,
        DayAlreadyHasSessions=51
    }
}
