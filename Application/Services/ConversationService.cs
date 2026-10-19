using AutoMapper;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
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
    public class ConversationService : BaseService<Conversation, ConversationDto, ConversationDto>, IConversationService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;
        private readonly INotificationService notificationService;

        public ConversationService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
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
            this.userRole = userRole;
            this.globalInfo = globalInfo;
            this.passwordHasher = passwordHasher;
            this.appSettings = appSettings;
            this.notificationService = notificationService;
        }
        public  async Task<Core.Repositories.Base.PagedResult<ConversationDto>> GetAll(ConversationPagingInputDto pagingInputDto)
        {
            var result = await unitOfWork.Conversation.GetAllAsync(pagingInputDto);

            var list = mapper.Map<IList<ConversationDto>>(result.Items);

            var response = new Core.Repositories.Base.PagedResult<ConversationDto>
            {
                Items = list,
                TotalCount = result.TotalCount
            };

            return response;
        }

        public async Task<Core.Repositories.Base.PagedResult<ConversationMessageDto>> GetAllMessages(ConversationPagingInputDto pagingInputDto)
        {
            var result = await unitOfWork.Conversation.GetAllMessagesAsync(pagingInputDto);

            var list = mapper.Map<IList<ConversationMessageDto>>(result.Items);

            var response = new Core.Repositories.Base.PagedResult<ConversationMessageDto>
            {
                Items = list,
                TotalCount = result.TotalCount
            };

            return response;
        }

        public override async Task<ConversationDto> GetById(long id)
        {
           var entity = await unitOfWork.Conversation.GetWithChildrenAsync(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper
                .Map<ConversationDto>(entity);
            return response;
        }

        public async Task SendMessage(ConversationMessageDto input)
        {
            if(input.ClubId <= 0)
                throw new AppException(ExceptionEnum.ClubRequired);
            if(globalInfo.Type == UserTypeEnum.Staff || globalInfo.Type == UserTypeEnum.Manager)
                if(!globalInfo.AssignedClubs.Any(y => y == input.ClubId))
                    throw new AppException(ExceptionEnum.NotAuthorized);

            Conversation entity = await unitOfWork.Conversation.GetByIdAsync(input.ConversationId);
            if (entity != null)
            {
                if (globalInfo.Type == UserTypeEnum.Player || globalInfo.Type == UserTypeEnum.Parent)
                {
                    if (entity.SenderUserId != globalInfo.UserId)
                        throw new AppException(ExceptionEnum.NotAuthorized);
                }
                else if (globalInfo.Type == UserTypeEnum.Staff || globalInfo.Type == UserTypeEnum.Manager)
                    if (!globalInfo.AssignedClubs.Any(y => y == entity.ClubId))
                        throw new AppException(ExceptionEnum.NotAuthorized);
            }
            else
            {
                if (globalInfo.Type == UserTypeEnum.Player || globalInfo.Type == UserTypeEnum.Parent)
                    entity = await unitOfWork.Conversation.GetWithSenderAndClub(globalInfo.UserId, input.ClubId);
                else
                    entity = await unitOfWork.Conversation.GetWithSenderAndClub(input.SenderUserId, input.ClubId);
            }

            var dateTime = EgyptDateTime.GetCurrentEgDateTime();
            if (entity == null)
            {
                entity = new Conversation
                {
                    SenderUserId = globalInfo.Type == UserTypeEnum.Player || globalInfo.Type == UserTypeEnum.Parent ? globalInfo.UserId: input.SenderUserId,
                    ClubId = input.ClubId,
                    LastMessageAt = dateTime,
                    LastMessage = input.Message,
                    IsLastMessageOpened = false,
                    IsLastMessageFromClub = globalInfo.Type != UserTypeEnum.Player && globalInfo.Type != UserTypeEnum.Parent,
                    Messages = new List<ConversationMessage>
                    {
                        new ConversationMessage
                        {
                            SentAt = dateTime,
                            Message = input.Message,
                            SenderUserId = globalInfo.UserId,
                            IsFromClub = globalInfo.Type != UserTypeEnum.Player && globalInfo.Type != UserTypeEnum.Parent
                        }
                    }
                };
                await unitOfWork.Conversation.AddAsync(entity);
                await unitOfWork.CompleteAsync();
            }
            else
            {
                entity.LastMessageAt = dateTime;
                entity.LastMessage = input.Message;
                entity.IsLastMessageOpened = false;
                entity.IsLastMessageFromClub = globalInfo.Type != UserTypeEnum.Player && globalInfo.Type != UserTypeEnum.Parent;
                await unitOfWork.Conversation.AddMessageAsync(new ConversationMessage
                {
                    ConversationId = entity.Id,
                    SentAt = dateTime,
                    Message = input.Message,
                    SenderUserId = globalInfo.UserId,
                    IsFromClub = globalInfo.Type != UserTypeEnum.Player && globalInfo.Type != UserTypeEnum.Parent
                });
                await unitOfWork.CompleteAsync();

            }
            try
            {


                if (globalInfo.Type == UserTypeEnum.Player || globalInfo.Type == UserTypeEnum.Parent)
                {
                    await notificationService.SentToPermission("لديك رسالة جديدة",input.Message, "Conversation", NotificationTypeEnum.ClientTypeReview, clubId: input.ClubId, infoId: null, infoDesc: null, route: "/app/conversations/"+entity.Id);
                }
                else
                {
                    await notificationService.SentNotificationByUserId(input.SenderUserId, "لديك رسالة جديدة" , input.Message, "/app/conversations/"+entity.Id);
                }
            }
            catch
            {

            }

        }
        public async Task SetAsRead(long conversationId)
        {
            var entity = await unitOfWork.Conversation.GetByIdAsync(conversationId);
            if (entity == null)
            {
                throw new AppException(ExceptionEnum.RecordNotExist);
            }
            if(globalInfo.Type==UserTypeEnum.Player ||globalInfo.Type == UserTypeEnum.Parent)
            {
                if(entity.SenderUserId != globalInfo.UserId)
                    throw new AppException(ExceptionEnum.NotAuthorized);
                if(entity.IsLastMessageFromClub)
                    entity.IsLastMessageOpened = true;
            }
            else
            {
                if (!globalInfo.AssignedClubs.Any(y => y == entity.ClubId))
                    throw new AppException(ExceptionEnum.NotAuthorized);
                if(!entity.IsLastMessageFromClub)
                    entity.IsLastMessageOpened = true;
            }
            await unitOfWork.CompleteAsync();
        }
    }
}
