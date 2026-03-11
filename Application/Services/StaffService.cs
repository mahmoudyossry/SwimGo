using AutoMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SwimGo.Application.Dto;
using SwimGo.Application.Mapper;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Notifications;
using SwimGo.Core.Repositories;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.Web;

namespace SwimGo.Application.Services
{
    public class StaffService : IStaffService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public StaffService(ApplicationUserManager userManager
            , IMapper mapper
            , RoleManager<ApplicationRole> roleManager
            , IUnitOfWork unitOfWork
            , IUserRoleRepository<IdentityUserRole<string>> userRole
            , GlobalInfo globalInfo
            ,IPasswordHasher<ApplicationUser> passwordHasher
            ,AppSettingsConfiguration appSettings
            )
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

        public virtual async Task<PagingResultDto<UserAllDto>> GetAll(UserPagingInputDto PagingInputDto)
        {
            var query = userManager.Users.AsQueryable();
            query = query.Include(x => x.UserClubs).ThenInclude(x=>x.Club);
            if (PagingInputDto.SearchTerm != null)
            {
                var filter = PagingInputDto.SearchTerm;
                query = query
                    .Where(u=>u.UserName.Contains(filter)||
                    u.Email.Contains(filter)||
                    u.FullName.Contains(filter)||
                    u.PhoneNumber.Contains(filter));
            }
            query = query.Where(x => x.Type == UserTypeEnum.Staff || x.Type == UserTypeEnum.Manager);
            query = query.Where(x =>x.UserClubs.Any(uc => globalInfo.AssignedClubs.Contains(uc.ClubId)));

            var order = query.OrderBy(PagingInputDto.OrderByField + " " + PagingInputDto.OrderType);

            var page = order.Skip((PagingInputDto.PageNumber * PagingInputDto.PageSize) - PagingInputDto.PageSize).Take(PagingInputDto.PageSize);

            var total = await query.CountAsync();

            var list = mapper
                .Map<IList<UserAllDto>>(await page.ToListAsync());

            var response = new PagingResultDto<UserAllDto>
            {
                Result = list,
                Total = total
            };

            return response;
        }
   

        public async Task<UserDto> GetById(string id)
        {
            var entity = await userManager.Users
                .Include(x => x.UserRoles)
                .FirstOrDefaultAsync(x => x.Id == id && x.UserClubs.Any(uc =>globalInfo.AssignedClubs.Contains(uc.ClubId)));
            var response = mapper.Map<UserDto>(entity);

            return response;
        }
        public async Task<UserDto> GetByIdWithoutChildren(string id)
        {
            var entity = await userManager.Users
                .FirstOrDefaultAsync(x => x.Id == id && x.UserClubs.Any(uc => globalInfo.AssignedClubs.Contains(uc.ClubId)));
            var response = mapper.Map<UserDto>(entity);

            return response;
        }

        public async Task Delete(string id)
        {
            var user = await userManager.Users
                .FirstOrDefaultAsync(x => x.Id == id && x.UserClubs.Any(uc =>globalInfo.AssignedClubs.Contains(uc.ClubId)));

            user.IsDeleted = true;

            await userManager.UpdateAsync(user);
        }

        public async Task<UserDto> Create(UserDto input)
        {
            input.userName = Guid.NewGuid().ToString();
            var userExists = await userManager.GetUserByPhoneAsync(input.PhoneNumber);
            if (userExists != null)
                throw new AppException(ExceptionEnum.RecordAlreadyExist);
            
            var user = mapper.Map<ApplicationUser>(input);
            user.Type = Core.Global.Enum.UserTypeEnum.Staff;

            unitOfWork.BeginTran();

            //saving user
            var result = await userManager.CreateAsync(user, input.Password);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordCreationFailed);
            input.Id=user.Id;

            //saving userRoles
            var userRoles = new List<IdentityUserRole<string>>();
            if (input.UserRoles == null||input.UserRoles.Count()==0)
            {
                userRoles.Add(new IdentityUserRole<string>() { UserId = user.Id, RoleId = "2829aaea-7a9a-4f92-90f6-46d269e3f34e" });
                foreach (var role in userRoles)
                {
                    role.UserId = user.Id;
                    if ((await roleManager.FindByIdAsync(role.RoleId)) == null)
                        throw new AppException(ExceptionEnum.RecordNotExist);
                }
            }
            else
            {
                
                foreach (var role in input.UserRoles)
                {
                    if ((await roleManager.FindByIdAsync(role.RoleId)) == null)
                        throw new AppException(ExceptionEnum.RecordNotExist);
                    userRoles.Add(new IdentityUserRole<string>() { UserId = user.Id, RoleId = role.RoleId });   
                }
            }
            
            await userRole.AddRangeAsync(userRoles);

            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            return input;
        }

        public async Task<UserUpdateDto> Update(UserUpdateDto input)
        {
            var entity = await userManager.Users.Include(x=>x.UserClubs).FirstOrDefaultAsync(x => x.Id == input.Id && x.UserClubs.Any(uc => globalInfo.AssignedClubs.Contains(uc.ClubId)));

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            mapper.Map(input, entity);
            
            unitOfWork.BeginTran();

            //saving user
            var result = await userManager.UpdateAsync(entity);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordUpdateFailed);

            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            return input;
        }

        public async Task StopStaff(string userId)
        {
            var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == userId && x.UserClubs.Any(uc => globalInfo.AssignedClubs.Contains(uc.ClubId)));
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            entity.IsActive = false;
            await unitOfWork.CompleteAsync();

        }
        public async Task ActiveStaff(string userId)
        {
            var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == userId && x.UserClubs.Any(uc =>globalInfo.AssignedClubs.Contains(uc.ClubId)));
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            entity.IsActive = true;
            await unitOfWork.CompleteAsync();

        }
    }
}
