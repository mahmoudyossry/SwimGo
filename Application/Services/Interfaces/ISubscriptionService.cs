using Microsoft.AspNetCore.Identity;
using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.IDto;

namespace SwimGo.Application.Services.Interfaces
{
    public interface ISubscriptionService : IService<Subscription, SubscriptionDto,SubscriptionDto>
    {
        Task<PagingResultDto<SubscriptionDto>> GetAll(SubscriptionPagingInputDto pagingInputDto);
        Task<bool> TransferCourse(TransferSubscriptionDto input);
        Task<bool> CancelSubscription(PaymentDto input);
        Task<bool> PayRemain(PaymentDto input);
        Task<bool> TakeAttendance(List<AttendanceSubscriptionDto> input);
        Task ValidateSubscription(SubscriptionDto input);
        Task<List<SubscriptionSessionDto>> GenerateSessions(SubscriptionDto subscription);
        Task<bool> IsDateHasSessions(long clubId, long? courseId, DateTime date, bool isWeekly);

    }
}
