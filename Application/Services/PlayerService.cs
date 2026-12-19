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
        private readonly INotificationService notificationService;

        public PlayerService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , ISubscriptionService subscriptionService
            , IUserRoleRepository<IdentityUserRole<string>> userRole
            , GlobalInfo globalInfo
            ,IPasswordHasher<ApplicationUser> passwordHasher
            ,AppSettingsConfiguration appSettings
            , INotificationService notificationService
            ) :base(unitOfWork,mapper)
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
            this.notificationService = notificationService;
        }
        public override async Task<PlayerDto> GetById(long id)
        {
            Player entity;
            if (globalInfo.Type == UserTypeEnum.Player || globalInfo.Type == UserTypeEnum.Parent)
                entity = await unitOfWork.Player.GetWithChildrenForPlayerAsync(id);
            else
                entity = await unitOfWork.Player.GetWithChildrenAsync(id);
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
            
            Player player = null;
            if (!string.IsNullOrEmpty(input.Phone))
                player = await unitOfWork.Player.GetPlayerByPhone(input.Phone);
            if (player != null)
            {
                if (player.PlayerClubs.Any(pc => pc.ClubId == input.ClubId))
                    throw new AppException(ExceptionEnum.PlayerAlreadyExist);
                player.PlayerClubs.Add(new PlayerClub { ClubId = input.ClubId, PlayerId = player.Id });
                if (input.NewSubscription != null)
                {
                    await subscriptionService.ValidateSubscription(input.NewSubscription);
                    if (player.Subscriptions == null)
                        player.Subscriptions = new List<Subscription>();
                    var subscription = mapper.Map<Subscription>(input.NewSubscription);
                    subscription.SubscriptionSessions = subscription.SubscriptionSessions?
                        .Select(s =>
                        {
                            s.PlayerId = 0;
                            s.Player = player;
                            return s;
                        }).ToList();
                    player.Subscriptions.Add(subscription);
                }
                await unitOfWork.CompleteAsync();
                return mapper.Map<PlayerDto>(player);
            }
            else
            {
                bool isOpenTransaction = false;
                //add parent if not exists
                if (!input.ParentId.HasValue && input.NewParent != null)
                {
                    var isExists = await unitOfWork.Player.IsParentPhoneExistsAsync(input.NewParent.Phone);
                    if (isExists)
                        throw new AppException(ExceptionEnum.PhoneAlreadyExist);
                    var parentUser = new ApplicationUser()
                    {
                        Email = input.NewParent.Email,
                        UserName = Guid.NewGuid().ToString(),
                        PhoneNumber = input.NewParent.Phone,
                        Type = Core.Global.Enum.UserTypeEnum.Parent,
                        FullName = input.NewParent.FullName,
                        IsActive = true,
                        ImgProfilePath = input.NewParent.ImagePath,
                    };
                    var parent = mapper.Map<Parent>(input.NewParent);
                    unitOfWork.BeginTran();
                    isOpenTransaction = true;
                    var result = await userManager.CreateAsync(parentUser, parentUser.PhoneNumber);

                    if (!result.Succeeded)
                        throw new AppException(ExceptionEnum.RecordCreationFailed);
                    parent.UserId = parentUser.Id;
                    await userRole.AddAsync(new IdentityUserRole<string>()
                    {
                        RoleId = "ff7195a5-9a71-48d6-9678-6e40109716c0",
                        UserId = parentUser.Id
                    });
                    var parentEntity = await unitOfWork.Player.AddParentAsync(parent);
                    await unitOfWork.CompleteAsync();
                    input.ParentId = parentEntity.Id;
                }
                // add player
                var playerUser = new ApplicationUser()
                {
                    Email = input.Email,
                    UserName = Guid.NewGuid().ToString(),
                    PhoneNumber = input.Phone,
                    Type = Core.Global.Enum.UserTypeEnum.Player,
                    FullName = input.FullName,
                    IsActive = true,
                    ImgProfilePath = input.ImagePath
                };
                if(!isOpenTransaction)
                    unitOfWork.BeginTran();

                var result1 = await userManager.CreateAsync(playerUser, playerUser.PhoneNumber);

                if (!result1.Succeeded)
                    throw new AppException(ExceptionEnum.RecordCreationFailed);
                await userRole.AddAsync(new IdentityUserRole<string>()
                {
                    RoleId = "fab4fac2-c546-41de-aebc-a14da6895711",
                    UserId = playerUser.Id
                });
                input.ParentId = input.ParentId == 0 || !input.ParentId.HasValue ? null : input.ParentId;
                var entity = mapper.Map<Player>(input);
                if (entity is null)
                {
                    throw new AppException(ExceptionEnum.MapperIssue);
                }

                if(entity.PlayerClubs == null)
                    entity.PlayerClubs = new List<PlayerClub>();
                entity.PlayerClubs.Add(new PlayerClub { ClubId = input.ClubId});

                if (input.NewSubscription != null)
                {
                    await subscriptionService.ValidateSubscription(input.NewSubscription);
                    entity.Subscriptions = new List<Subscription>();
                    var subscription = mapper.Map<Subscription>(input.NewSubscription);
                    subscription.SubscriptionSessions = subscription.SubscriptionSessions?
                        .Select(s =>
                        {
                            s.PlayerId = 0;
                            s.Player = entity;
                            return s;
                        }).ToList();
                    entity.Subscriptions.Add(subscription);
                }
                var playerEntity = await unitOfWork.Player.AddAsync(entity);
                await unitOfWork.CompleteAsync();
                unitOfWork.CommitTran();
                var response = mapper.Map<PlayerDto>(playerEntity);
                return response;
            }
        }
        public override async Task<PlayerDto> Update(PlayerDto input)
        {
            if (await unitOfWork.Player.IsPhoneExistsAsync(input.ClubId, input.Phone , input.Id))
                throw new AppException(ExceptionEnum.PhoneAlreadyExist);

            var entity = await unitOfWork.Player.GetWithChildrenAsync(input.Id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            bool isOpenTransaction = false;
            if (!input.ParentId.HasValue && input.Parent != null)
            {
                var isExists = await unitOfWork.Player.IsParentPhoneExistsAsync(input.Parent.Phone);
                if (isExists)
                    throw new AppException(ExceptionEnum.ParentAlreadyExist);
                var parentUser = new ApplicationUser()
                {
                    Email = input.Parent.Email,
                    UserName = Guid.NewGuid().ToString(),
                    PhoneNumber = input.Parent.Phone,
                    Type = Core.Global.Enum.UserTypeEnum.Parent,
                    FullName = input.Parent.FullName,
                    IsActive = true,
                    ImgProfilePath = input.Parent.ImagePath
                };
                var parent = mapper.Map<Parent>(input.Parent);
                unitOfWork.BeginTran();
                isOpenTransaction = true;
                var result = await userManager.CreateAsync(parentUser, parentUser.PhoneNumber);

                if (!result.Succeeded)
                    throw new AppException(ExceptionEnum.RecordCreationFailed);
                parent.UserId = parentUser.Id;
                var parentEntity = await unitOfWork.Player.AddParentAsync(parent);
                await unitOfWork.CompleteAsync();
                input.ParentId = parentEntity.Id;
            }
            mapper.Map(input, entity, typeof(PlayerDto), typeof(Player));

            await unitOfWork.CompleteAsync();
            if (isOpenTransaction)
                unitOfWork.CommitTran();
            return input;
        }
        public  async Task<bool> UpgradeLevel(ChangeSkillLevelDto input)
        {
            var entity = await unitOfWork.Player.GetByIdAsync(input.PlayerId);
            if(entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
            entity.SkillLevel = input.SkillLevel;
            entity.Floating = input.Floating;
            entity.Breathing = input.Breathing;
            entity.Freestyle = input.Freestyle;
            entity.Backstroke = input.Backstroke;
            entity.Butterfly = input.Butterfly;
            entity.Starts = input.Starts;
            entity.LevelNote = input.LevelNote;

            return await unitOfWork.CompleteAsync () > 0;
        }

        public  async Task<bool> IsPhoneExists(long clubId ,string phone)
        {
            if(globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type!= UserTypeEnum.SubAdmin && !globalInfo.AssignedClubs.Any(x=>x == clubId))
                throw new AppException(ExceptionEnum.NotAuthorized);

            var isExist = await unitOfWork.Player.IsPhoneExistsAsync(clubId, phone);

            return isExist;
        }

        public  async Task<ParentDto> GetParentByPhone(string phone)
        {
            var parent = await unitOfWork.Player.GetParentByPhone(phone);

            return mapper.Map<ParentDto>(parent);
        }

        public async Task<ParentDto> CreateParent(ParentDto input)
        {
            var isExists = await unitOfWork.Player.IsParentPhoneExistsAsync(input.Phone);
            if (isExists)
                throw new AppException(ExceptionEnum.PhoneAlreadyExist);

            var parentUser = new ApplicationUser()
            {
                Email = input.Email,
                UserName = Guid.NewGuid().ToString(),
                PhoneNumber = input.Phone,
                Type = UserTypeEnum.Parent,
                FullName = input.FullName,
                IsActive = true,
                ImgProfilePath = input.ImagePath,
            };
            var parent = mapper.Map<Parent>(input);
            unitOfWork.BeginTran();
            var result = await userManager.CreateAsync(parentUser, parentUser.PhoneNumber);

            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordCreationFailed);

            parent.UserId = parentUser.Id;
            parent.IsActive = true;
            await userRole.AddAsync(new IdentityUserRole<string>()
            {
                RoleId = "ff7195a5-9a71-48d6-9678-6e40109716c0",
                UserId = parentUser.Id
            });
            var parentEntity = await unitOfWork.Player.AddParentAsync(parent);
            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            return mapper.Map<ParentDto>(parentEntity);
        }
        public  async Task<List<PlayerDto>> GetMyChildren()
        {
            var parent = await unitOfWork.Player.GetPlayerChildren(globalInfo.AccountUserId.Value);

            return mapper.Map<List<PlayerDto>>(parent);
        }

        public  async Task<PlayerDto> GetPlayerByPhone(string phone)
        {
            var player = await unitOfWork.Player.GetPlayerByPhone(phone);

            return mapper.Map<PlayerDto>(player);
        }

        public  async Task<PlayerDto> GetPlayerClubs(long id)
        {
            var player = await unitOfWork.Player.GetWithClubsForPlayerAsync(id);

            return mapper.Map<PlayerDto>(player);
        }
        public  async Task<List<PlayerDto>> GetAllLastMonthActive(long? courseId)
        {
            var player = await unitOfWork.Player.GetAllLastMonthActive(courseId);

            return mapper.Map<List<PlayerDto>>(player);
        }

        public  async Task NotifyPlayer(long playerId, string title, string body, string route)
        {
            var player = await unitOfWork.Player.GetByIdWithUser(playerId);

            if (player != null && player.UserId != null)
            {
                notificationService.QueuePushNotification(player.UserId, player.User.DeviceToken, title, body, route);
                if (player.ParentId != null && player.Parent.UserId != null)
                    notificationService.QueuePushNotification(player.Parent.UserId, player.Parent.User.DeviceToken, title, body, route);
            }
        }
    }
}
