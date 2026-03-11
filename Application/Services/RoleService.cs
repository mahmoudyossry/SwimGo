using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimGo.Application.Dto;
using SwimGo.Application.Mapper;
using SwimGo.Application.Middlewares;
using SwimGo.Application.Services;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Data;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IRolePermissionRepository<RolePermission> rolePermissionRepository;
        private readonly GlobalInfo globalInfo;

        public RoleService(RoleManager<ApplicationRole> roleManager
            , IMapper mapper
            , IUnitOfWork unitOfWork
            , IRolePermissionRepository<RolePermission> rolePermissionRepository
            ,GlobalInfo globalInfo
            )
        {
            this.roleManager = roleManager;
            this.mapper = mapper;
            this.unitOfWork = unitOfWork;
            this.rolePermissionRepository = rolePermissionRepository;
            this.globalInfo = globalInfo;
        }
        public virtual async Task<PagingResultDto<RoleDto>> GetAll(PagingInputDto PagingInputDto)
        {
            var query = roleManager.Roles.AsQueryable();
            query = query.Where(x=>(globalInfo.Type == UserTypeEnum.Admin|| globalInfo.Type == UserTypeEnum.SubAdmin)
                            ||(x.IsShared)||(globalInfo.AssignedClubs.Any(y=>y==x.ClubId)));
            if (PagingInputDto.SearchTerm != null)
            {
                var filter = PagingInputDto.SearchTerm;
                query = query.Where(u => u.Name.Contains(filter));
            }
            
            var order = query.OrderBy(PagingInputDto.OrderByField + " " + PagingInputDto.OrderType);

            var page = order.Skip((PagingInputDto.PageNumber * PagingInputDto.PageSize) - PagingInputDto.PageSize).Take(PagingInputDto.PageSize);

            var total = await query.CountAsync();

            var list = mapper.Map<IList<RoleDto>>(await page.ToListAsync());

            var response = new PagingResultDto<RoleDto>
            {
                Result = list,
                Total = total
            };

            return response;
        }

        public async Task<RoleDto> GetById(string id)
        {
            var entity = await roleManager.Roles.Include(x => x.RolePermissions).ThenInclude(x=>x.Permission).FirstOrDefaultAsync(x => x.Id == id);
            //var entity = await roleManager.Roles.Include(x => x.RolePermissions).FirstOrDefaultAsync(x => x.Id == id);
            var response = mapper.Map<RoleDto>(entity);

            return response;
        }

        public async Task Delete(string id)
        {
            var role = await roleManager.FindByIdAsync(id);

            role.IsDeleted = true;

            await roleManager.UpdateAsync(role);
        }

        public async Task<RoleDto> Create(RoleDto input)
        {
            var roleExists = await roleManager.FindByNameAsync(input.Name);
            if (roleExists != null)
                throw new AppException(ExceptionEnum.RecordAlreadyExist);
            unitOfWork.BeginTran();

            var entity = mapper.Map<ApplicationRole>(input);
            var result = await roleManager.CreateAsync(entity);

            var newAddedRolePermissions = mapper.Map<List<RolePermission>>(input.RolePermissions);
            newAddedRolePermissions.ForEach(x => x.RoleId = entity.Id);
            await rolePermissionRepository.AddRangeAsync(newAddedRolePermissions);

            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordCreationFailed);

            return input;
        }

        public async Task<RoleDto> Update(RoleDto input)
        {
            //var entity = await roleManager.Roles.Include(x => x.RolePermissions).FirstOrDefaultAsync(x => x.Id == input.Id);
            var entity = await roleManager.Roles.Include(x => x.RolePermissions).FirstOrDefaultAsync(x => x.Id == input.Id);
            if (entity == null)
                throw new AppException(ExceptionEnum.RecordNotExist);


            mapper.Map(input, entity, typeof(RoleDto), typeof(ApplicationRole));

            unitOfWork.BeginTran();

            var result = await roleManager.UpdateAsync(entity);
            if (!result.Succeeded)
                throw new AppException(ExceptionEnum.RecordUpdateFailed);

            //**saving userRoles

            //add new permissions
            var exsitedRolePermissionsIds = await rolePermissionRepository.GetRolePermissionsIdsByRoleID(input.Id);
            var newAddedRolePermissions = mapper.Map<List<RolePermission>>(input.RolePermissions.Where(x => !exsitedRolePermissionsIds.Contains(x.PermissionId.ToString())));
            newAddedRolePermissions.ForEach(x => x.RoleId = input.Id);
            await rolePermissionRepository.AddRangeAsync(newAddedRolePermissions);

            //delete removed permissions
            var permissionIds = input.RolePermissions.Select(x => x.PermissionId.ToString()).ToArray();
            var removedRoles = await rolePermissionRepository.GetRemovedRolePermissionsIdsByRoleID(input.Id, permissionIds);
            await rolePermissionRepository.DeleteAsync(removedRoles.AsEnumerable());

            //**

            await unitOfWork.CompleteAsync();
            unitOfWork.CommitTran();

            return input;
        }

        public async Task<IList<PermissionDto>> GetAllPermissions()
        {
            IList<PermissionDto> response;

            var currTenantPermissions = await unitOfWork.Permission.GetAllAsList();
            response = mapper.Map<IList<PermissionDto>>(currTenantPermissions);
            return response;
        }
        
        public async Task<IList<PermissionTreeDto>> GetAllPermissionsTree()
        {
            var permissionsList = await GetAllPermissions();
            List<PermissionTreeDto> response = new List<PermissionTreeDto>();
            var perantList=permissionsList.Where(r=>!r.Name.Contains(".")&&r.Show).ToList();
            var childList=permissionsList.Where(r=>r.Name.Contains(".")).ToList();
            
            foreach (var permission in perantList)
            {
                if (!response.Any(x => x.Label == permission.CategoryName))
                {
                    PermissionTreeDto permissionRoot = new PermissionTreeDto() { key = 0, Label = permission.CategoryName, Children = new List<PermissionTreeDto>() };
                    response.Add(permissionRoot);
                }

                var permissionNode=response.FirstOrDefault(x=>x.Label==permission.CategoryName);
                permissionNode.Children.Add(new PermissionTreeDto() { key=permission.Id,Label=permission.Name,Children = new List<PermissionTreeDto>() } );

                foreach (var child in childList)
                {
                    if (child.Name.StartsWith(permission.Name + "."))
                    {
                        permissionNode.Children.FirstOrDefault(x=>x.Label==permission.Name).Children
                            .Add(new PermissionTreeDto() { key = child.Id, Label = child.Name, Children = new List<PermissionTreeDto>() });
                    }
                }

            }
            return response;
        }
    }
}
