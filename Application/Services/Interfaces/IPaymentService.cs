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
    public interface IPaymentService : IService<Payment, PaymentDto,PaymentDto>
    {
        Task<PaymentPageResult<PaymentDto>> GetAll(PaymentPagingInputDto pagingInputDto);
        Task<PaymentDto> AddExpenses(PaymentDto input);
    }
}
