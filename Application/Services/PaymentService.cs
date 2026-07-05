using AutoMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimGo.Application.Dto;
using SwimGo.Application.Mapper;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base; 
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Helper;
using SwimGo.Core.IDto;
using SwimGo.Core.Notifications;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Numerics;
using System.Threading.Tasks;
using System.Web;

namespace SwimGo.Application.Services
{
    public class PaymentService : BaseService<Payment, PaymentDto, PaymentDto>, IPaymentService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public PaymentService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , IUserRoleRepository<IdentityUserRole<string>> userRole
            , GlobalInfo globalInfo
            ,IPasswordHasher<ApplicationUser> passwordHasher
            ,AppSettingsConfiguration appSettings
            ):base(unitOfWork,mapper)
        {
            this.userManager = userManager;
            this.mapper = mapper;
            this.roleManager = roleManager;
            this.unitOfWork = unitOfWork;
            this.userRole = userRole;
            this.globalInfo = globalInfo;
            this.passwordHasher = passwordHasher;
            this.appSettings = appSettings;
        }
        public  async Task<PaymentPageResult<PaymentDto>> GetAll(PaymentPagingInputDto pagingInputDto)
        {
            var result = await unitOfWork.Payment.GetAllAsync(pagingInputDto);

            var list = mapper.Map<IList<PaymentDto>>(result.Result);

            var response = new PaymentPageResult<PaymentDto>
            {
                Result = list,
                Total = result.Total,
                TotalInput = result.TotalInput,
                TotalOutput = result.TotalOutput,
                TotalCash = result.TotalCash,
                TotalVisa = result.TotalVisa
            };

            return response;
        }
        public override async Task<PaymentDto> GetById(long id)
        {
           var entity = await unitOfWork.Payment.GetWithChildrenAsync(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<PaymentDto>(entity);
            return response;
        }
        public async Task<PaymentDto> AddExpenses(PaymentDto input)
        {
            if (globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Contains(input.ClubId))
                throw new AppException(ExceptionEnum.ClubRequired);
            input.CourseTypeId = (int)CourseTypeEnum.Expenses;
            if(input.Amount <= 0)
            {
                throw new AppException(ExceptionEnum.InvalidAmount);
            }
            input.Amount = input.Amount * -1;
            var payment = mapper.Map<Payment>(input);
            if (payment is null)
            {
                throw new AppException(ExceptionEnum.MapperIssue);
            }
            payment.IsExpense = true;
            payment.SubscriptionId = null;
            var entity = await unitOfWork.Payment.AddAsync(payment);

            await unitOfWork.CompleteAsync();

            var response = mapper.Map<PaymentDto>(entity);
            return response;
        }
    }
}
