using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SwimGo.Application.Dto;
using SwimGo.Application.Mapper;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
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
using SwimGo.Core.Global.Enum;
using System.Text;
using AutoMapper;

namespace SwimGo.Application.Services
{
    public class UserService : IUserService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly ApplicationUserManager userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
        private readonly GlobalInfo globalInfo;
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;
        private readonly AppSettingsConfiguration appSettings;

        public UserService(ApplicationUserManager userManager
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
            query = query.Where(x => !x.IsDeleted &&
                        (globalInfo.Type == UserTypeEnum.Admin || globalInfo.Type == UserTypeEnum.SubAdmin || x.UserClubs.Any(uc => globalInfo.AssignedClubs.Contains(uc.ClubId))));
            if (PagingInputDto.SearchTerm != null)
            {
                var filter = PagingInputDto.SearchTerm;
                query = query
                    .Where(u => u.UserName.Contains(filter) ||
                    u.Email.Contains(filter) ||
                    u.FullName.Contains(filter) ||
                    u.PhoneNumber.Contains(filter));
            }

            if (PagingInputDto.ClubId != null)
                query = query.Where(x => x.UserClubs.Any(c=>c.ClubId == PagingInputDto.ClubId));

            if (PagingInputDto.TypeId != null)
                query = query.Where(x => x.Type == (UserTypeEnum)PagingInputDto.TypeId);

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
                .Include(x => x.UserRoles).Include(x=>x.UserClubs).ThenInclude(x=>x.Club)
                .FirstOrDefaultAsync(x => x.Id == id);
            var response = mapper.Map<UserDto>(entity);

            return response;
        }
        public async Task<List<UserDto>> GetByIds(string[] userIds)
        {
            var entity = await userManager.Users.Where(x => userIds.Contains(x.Id))
                .Include(x => x.UserRoles).Include(x=>x.UserClubs).ThenInclude(x=>x.Club)
                .ToListAsync();
            var response = mapper.Map<List<UserDto>>(entity);

            return response;
        }
        public async Task<UserDto> GetByIdWithoutChildren(string id)
        {
            var entity = await userManager.Users
                .FirstOrDefaultAsync(x => x.Id == id);
            var response = mapper.Map<UserDto>(entity);

            return response;
        }
        public async Task<List<string>> GetAllDeviceToken()
        {
            var tokens = await userManager.Users.AsNoTracking()
                .Where(x => !string.IsNullOrEmpty(x.DeviceToken)).Select(x=>x.DeviceToken).ToListAsync();

            return tokens;
        }

        public async Task Delete(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            user.IsDeleted = true;

            await userManager.UpdateAsync(user);
        }
        public async Task UndoDelete(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            user.IsDeleted = false;

            await userManager.UpdateAsync(user);
        }
        public async Task HardDelete(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            await userManager.DeleteAsync(user);
        }

        public async Task<UserDto> Create(UserDto input)
        {
            input.userName = Guid.NewGuid().ToString();
            var userExists = await userManager.GetUserByPhoneAsync(input.PhoneNumber);
            if (userExists != null)
                throw new AppException(ExceptionEnum.RecordAlreadyExist);
            
            var user = mapper.Map<ApplicationUser>(input);

            if (globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin && input.UserClubs.Count() == 0)
                throw new AppException(ExceptionEnum.ClubRequired);

            user.IsActive = true;
            unitOfWork.BeginTran();

            //saving user
            var result = await userManager.CreateAsync(user, input.Password);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordCreationFailed);
            input.Id=user.Id;
            
            //saving userRoles
            var userRoles = mapper.Map<List<IdentityUserRole<string>>>(input.UserRoles);
            foreach (var role in userRoles)
            {
                role.UserId = user.Id;
                if ((await roleManager.FindByIdAsync(role.RoleId)) == null)
                    throw new AppException(ExceptionEnum.RecordNotExist);
            }
            await userRole.AddRangeAsync(userRoles);

            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            return input;
        }

        public async Task<UserUpdateDto> Update(UserUpdateDto input)
        {
            var entity = await userManager.Users.Include(x=>x.UserClubs).FirstOrDefaultAsync(x => x.Id == input.Id);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            if (globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin && input.UserClubs.Count() == 0)
                throw new AppException(ExceptionEnum.ClubRequired);

            mapper.Map(input, entity);
            
            unitOfWork.BeginTran();

            //saving user
            var result = await userManager.UpdateAsync(entity);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordUpdateFailed);

            //**saving userRoles

            //add new user roles
            var exsitedRolesIds = await userRole.GetUserRoleIdsByUserID(input.Id);
            if (input.UserRoles == null) input.UserRoles = new List<UserRoleDto>();
            var newAddedRoles = mapper.Map<List<IdentityUserRole<string>>>(input.UserRoles.Where(x => !exsitedRolesIds.Contains(x.RoleId)));
            newAddedRoles.ForEach(x => x.UserId = input.Id);
            await userRole.AddRangeAsync(newAddedRoles);

            //delete removed roles
            var rolesIds = input.UserRoles.Select(x => x.RoleId).ToArray();
            var removedRoles = await userRole.GetRemovedUserRoleIdsByUserID(input.Id, rolesIds);
            await userRole.DeleteAsync(removedRoles.AsEnumerable());

            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            return input;
        }

        public async Task<bool> UpdateDeviceToken(string token)
        {
            var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == globalInfo.UserId);

            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            entity.DeviceToken = token;
               
            await unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<UserUpdateDto> UpdateWithoutChildren(UserUpdateDto input)
        {
            var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == input.Id);
            
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            mapper.Map(input, entity);
            //saving user
            var result = await userManager.UpdateAsync(entity);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordUpdateFailed);

            await unitOfWork.CompleteAsync();
            return input;
        }

        public async Task ForgetPassword(string userId)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(x =>  (!x.IsDeleted)&& x.Id.Equals(userId));
            if(user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var token =await userManager.GeneratePasswordResetTokenAsync(user);
            string url = appSettings.JWT.Audience + "/login/forgetpassword/" + HttpUtility.UrlEncode(user.Id) + "/" + HttpUtility.UrlEncode(token);
        }
        public async Task<bool> ConfirmForgetPassword(ForgetPasswordDto input)
        {
            var user = await userManager.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == input.UserId);
             if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var result= await userManager.ResetPasswordAsync(user,input.Token,input.Password);
            return result.Succeeded;
        }

        public async Task<string> GenerateUserPassword(string userId)
        {
            var user = await userManager.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == userId);
             if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            if ((globalInfo.Type != UserTypeEnum.Admin && globalInfo.Type != UserTypeEnum.SubAdmin) && !globalInfo.AssignedClubs.Any(y=>user.UserClubs.Any(r=>r.ClubId==y)))
                throw new AppException(ExceptionEnum.RecordNotExist);

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var password = GenerateRandomPassword(8);
            var result= await userManager.ResetPasswordAsync(user,token,password);
            return password;
        }

        public async Task<bool> ResetPassword(ResetPasswordDto input)
        {
            var user = await userManager.FindByIdAsync(globalInfo.UserId);

            if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            if(!await userManager.CheckPasswordAsync(user, input.OldPassword))
                throw new AppException(ExceptionEnum.WrongCredentials);

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var result = await userManager.ResetPasswordAsync(user, token, input.NewPassword);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordUpdateFailed);

            return true;
        }

        public async Task<SessionDto> GetUserSession()
        {
            var (user, permissions) = await userManager.GetUserSession(globalInfo.UserId);

            var response = mapper.Map<SessionDto>(user);

            response.Permissions = permissions;

            return response;
        }
        public async Task<UserAllDto[]> GetUsersPermission(string permission , long? clubId = null)
        {
            var users= await userManager.GetUsersPermission(permission, clubId);
            var response = mapper.Map<UserAllDto[]>(users);
            return response;
        }        
        public async Task StopUser(string userId)
        {
            var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            entity.IsActive = false;
            await unitOfWork.CompleteAsync();

        }
        public async Task ActiveUser(string userId)
        {
            var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            entity.IsActive = true;
            await unitOfWork.CompleteAsync();

        }
        private string GenerateRandomPassword(int length)
        {
            string validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-_+=";
            StringBuilder sb = new StringBuilder();
            Random random = new Random();

            // Ensure the password has at least one capital letter and one special character
            sb.Append((char)random.Next(65, 91)); // Add at least one capital letter
            sb.Append(random.Next(0, 9)); // Add at least one number
            sb.Append(validChars[random.Next(validChars.Length - 11, validChars.Length - 1)]); // Add at least one special character


            // Fill the rest of the password
            for (int i = 3; i < length; i++)
            {
                sb.Append(validChars[random.Next(validChars.Length)]);
            }

            return sb.ToString();
        }
    }
}
