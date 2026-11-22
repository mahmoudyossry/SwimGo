using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.Web;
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
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastracture.Migrations;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories.Base;

namespace SwimGo.Application.Services
{
    public class ClubService : BaseService<Club, ClubDto, ClubDto>, IClubService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public ClubService(
            ApplicationUserManager userManager,
            IMapper mapper,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork unitOfWork,
            IUserRoleRepository<IdentityUserRole<string>> userRole,
            GlobalInfo globalInfo,
            IPasswordHasher<ApplicationUser> passwordHasher,
            AppSettingsConfiguration appSettings
        )
            : base(unitOfWork, mapper)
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

        public override async Task<ClubDto> GetById(long id)
        {
            var entity = await unitOfWork.Club.GetWithChildren(id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var response = mapper.Map<ClubDto>(entity);
            return response;
        }

        public override async Task<ClubDto> Create(ClubDto input)
        {
            if (
                input.WorkingTo <= input.WorkingFrom
                || (input.WorkingTo - input.WorkingFrom).Days > 1
            )
                throw new AppException(ExceptionEnum.InvalidWorkingHours);

            var entity = mapper.Map<Club>(input);

            if (entity == null)
                throw new AppException(ExceptionEnum.MapperIssue);

            entity.CourseTypes = new List<CourseType>();
            entity.Levels = new List<Level>();
            entity.AgeGroups = new List<AgeGroup>();
            entity.ClubDaysoff = new List<ClubDayoff>();
            entity.ClubCourseDays = new List<ClubCourseDays>();

            // Add child collections
            AddClubChildren(entity, input);

            await unitOfWork.Club.AddAsync(entity);

            await unitOfWork.CompleteAsync();
            return mapper.Map<ClubDto>(entity);
        }

        public override async Task<ClubDto> Update(ClubDto input)
        {
            if (
                input.WorkingTo <= input.WorkingFrom
                || (input.WorkingTo - input.WorkingFrom).Days > 1
            )
                throw new AppException(ExceptionEnum.InvalidWorkingHours);

            var entity = await unitOfWork.Club.GetWithChildren(input.Id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            // detect new days off
            var existingDaysOff = entity.ClubDaysoff ?? new List<ClubDayoff>();
            var newDaysOff = input.ClubDaysoff ?? new List<ClubDayoffDto>();
            var addedDays = newDaysOff
                .Where(x =>
                    !existingDaysOff.Any(e =>
                        e.IsWeekly == x.IsWeekly
                        && e.DayOfWeek == x.DayOfWeek
                        && e.Date.Value == DateOnly.FromDateTime(x.Date.Value)
                    )
                )
                .ToList();

            foreach (var day in addedDays)
            {
                var hasSessions = await unitOfWork.Subscription.IsDateHasSessions(
                    entity.Id,
                    null,
                    day.Date.Value,
                    day.IsWeekly
                );

                if (hasSessions)
                    throw new AppException(ExceptionEnum.DayAlreadyHasSessions);
            }

            mapper.Map(input, entity, typeof(ClubDto), typeof(Club));

            UpdateClubChildren(entity, input);

            await unitOfWork.CompleteAsync();
            return input;
        }

        public async Task UpdateDiscountPassword(long clubId, string password, DateTime expireDate)
        {
            if (
                !globalInfo.AssignedClubs.Contains(clubId)
                && globalInfo.Type != UserTypeEnum.Admin
                && globalInfo.Type != UserTypeEnum.SubAdmin
            )
                throw new AppException(ExceptionEnum.NotAuthorized);
            var entity = await unitOfWork.Club.GetByIdAsync(clubId);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            entity.DiscountPassword = password;
            entity.DiscountPasswordExpiry = expireDate;

            await unitOfWork.CompleteAsync();
        }

        private void AddClubChildren(Club entity, ClubDto input)
        {
            entity.CourseTypes = (input.CourseTypes ?? new List<CourseTypeDto>())
                .Select(dto =>
                {
                    var item = mapper.Map<CourseType>(dto);
                    item.Id = 0;
                    item.ClubId = entity.Id; // EF relationship will also handle this
                    return item;
                }).ToList();

            entity.Levels = (input.Levels ?? new List<LevelDto>())
                .Select(dto =>
                {
                    var item = mapper.Map<Level>(dto);
                    item.Id = 0;
                    return item;
                }).ToList();

            entity.AgeGroups = (input.AgeGroups ?? new List<AgeGroupDto>())
                .Select(dto =>
                {
                    var item = mapper.Map<AgeGroup>(dto);
                    item.Id = 0;
                    return item;
                }).ToList();

            entity.ClubDaysoff = (input.ClubDaysoff ?? new List<ClubDayoffDto>())
                .Select(dto =>
                {
                    var item = mapper.Map<ClubDayoff>(dto);
                    item.Id = 0;
                    return item;
                }).ToList();

            entity.ClubCourseDays = (input.ClubCourseDays ?? new List<ClubCourseDaysDto>())
                .Select(dto =>
                {
                    var item = mapper.Map<ClubCourseDays>(dto);
                    item.Id = 0;
                    return item;
                }).ToList();
        }
        private void UpdateClubChildren(Club entity, ClubDto input)
        {
            // Course Types
            SyncCollection(
                entity.CourseTypes,
                input.CourseTypes,
                x => x.Id,
                x => x.Id,
                (dto, item) => mapper.Map(dto, item),
                dto => mapper.Map<CourseType>(dto),
                item => item.ClubId = entity.Id
            );

            // Levels
            SyncCollection(
                entity.Levels,
                input.Levels,
                x => x.Id,
                x => x.Id,
                (dto, item) => mapper.Map(dto, item),
                dto => mapper.Map<Level>(dto),
                item => item.ClubId = entity.Id
            );

            // Age Groups
            SyncCollection(
                entity.AgeGroups,
                input.AgeGroups,
                x => x.Id,
                x => x.Id,
                (dto, item) => mapper.Map(dto, item),
                dto => mapper.Map<AgeGroup>(dto),
                item => item.ClubId = entity.Id
            );

            // Days Off
            SyncCollection(
                entity.ClubDaysoff,
                input.ClubDaysoff,
                x => x.Id,
                x => x.Id,
                (dto, item) => mapper.Map(dto, item),
                dto => mapper.Map<ClubDayoff>(dto),
                item => item.ClubId = entity.Id
            );

            // Club Course Days
            SyncCollection(
                entity.ClubCourseDays,
                input.ClubCourseDays,
                x => x.Id,
                x => x.Id,
                (dto, item) => mapper.Map(dto, item),
                dto => mapper.Map<ClubCourseDays>(dto),
                item => item.ClubId = entity.Id
            );
        }

        private void SyncCollection<TEntity, TDto>(
     ICollection<TEntity> existingItems,
     ICollection<TDto>? incomingItems,
     Func<TEntity, long> getEntityId,
     Func<TDto, long> getDtoId,
     Action<TDto, TEntity> updateEntity,
     Func<TDto, TEntity> createEntity,
     Action<TEntity> setParent)
     where TEntity : class
        {
            incomingItems ??= new List<TDto>();

            var existingList = existingItems.ToList();

            var incomingIds = incomingItems
                .Where(x => getDtoId(x) > 0)
                .Select(getDtoId)
                .ToHashSet();

            // Remove items deleted by the user
            var deletedItems = existingList
                .Where(x => !incomingIds.Contains(getEntityId(x)))
                .ToList();

            foreach (var item in deletedItems)
                existingItems.Remove(item);

            // Update existing items or add new ones
            foreach (var dto in incomingItems)
            {
                var id = getDtoId(dto);

                var existingEntity = id > 0
     ? existingList.FirstOrDefault(x => getEntityId(x) == id)
     : null;

                if (id > 0 && existingEntity == null)
                    throw new AppException(ExceptionEnum.RecordNotExist);

                if (existingEntity != null)
                {
                    updateEntity(dto, existingEntity);
                }
                else
                {
                    var newEntity = createEntity(dto);
                    setParent(newEntity);
                    existingItems.Add(newEntity);
                }
            }
        }
    }
}
