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
    public class PlayerService : BaseService<Player, PlayerDto, PlayerCreateDto, PlayerDto, PlayerDto>, IPlayerService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly ISubscriptionService subscriptionService;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public PlayerService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , ISubscriptionService subscriptionService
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
            this.subscriptionService = subscriptionService;
            this.userRole = userRole;
            this.globalInfo = globalInfo;
            this.passwordHasher = passwordHasher;
            this.appSettings = appSettings;
        }
        public override async Task<PlayerDto> GetById(long id)
        {
           var entity = await unitOfWork.Player.GetWithChildrenAsync(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<PlayerDto>(entity);
            return response;
        }

        public override async Task<PlayerDto> Create(PlayerCreateDto input)
        {
            if (globalInfo.Type!=UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Contains(input.ClubId))
                throw new AppException(ExceptionEnum.NotAuthorized);
            if (await unitOfWork.Player.IsPhoneExistsAsync(input.ClubId, input.Phone))
                throw new AppException(ExceptionEnum.PhoneAlreadyExist);


            var entity = mapper.Map<Player>(input);
            if (entity is null)
            {
                throw new AppException(ExceptionEnum.MapperIssue);
            }
            if (input.NewSubscription != null)
            {
                await subscriptionService.ValidateSubscription(input.NewSubscription);
                entity.Subscriptions = new List<Subscription>();
                var subscription = mapper.Map<Subscription>(input.NewSubscription);
                subscription.SubscriptionSessions = subscription.SubscriptionSessions?
                    .Select(s => {
                        s.PlayerId = 0; 
                        s.Player = entity;
                        return s;
                    }).ToList();
                entity.Subscriptions.Add(subscription);
            }
            var player = await unitOfWork.Player.AddAsync(entity);
            await unitOfWork.CompleteAsync();

            var response = mapper.Map<PlayerDto>(player);
            return response;
        }
        public override async Task<PlayerDto> Update(PlayerDto input)
        {
            if (await unitOfWork.Player.IsPhoneExistsAsync(input.ClubId, input.Phone , input.Id))
                throw new AppException(ExceptionEnum.PhoneAlreadyExist);

            var entity = await unitOfWork.Player.GetWithChildrenAsync(input.Id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            mapper.Map(input, entity, typeof(PlayerDto), typeof(Player));

            await unitOfWork.CompleteAsync();
            return input;
        }
        public  async Task<bool> UpgradeLevel(long playerId ,int newLevel)
        {
            var entity = await unitOfWork.Player.GetByIdAsync(playerId);
            if(entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            entity.SkillLevel = newLevel;

            return await unitOfWork.CompleteAsync () > 0;
        }

        public  async Task<bool> IsPhoneExists(long clubId ,string phone)
        {
            if(globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type!= UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Any(x=>x == clubId))
                throw new AppException(ExceptionEnum.NotAuthorized);

            var isExist = await unitOfWork.Player.IsPhoneExistsAsync(clubId, phone);

            return isExist;
        }
    }
}
