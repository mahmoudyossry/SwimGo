using Microsoft.AspNetCore.Identity;
using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Application.Services.Interfaces
{
    public interface IStaffService
    {
        Task<PagingResultDto<UserAllDto>> GetAll(UserPagingInputDto pagingInputDto);
        Task<UserDto> GetById(string id);
        Task<UserDto> GetByIdWithoutChildren(string id);
        Task Delete(string id);
        Task<UserDto> Create(UserDto input);
        Task<UserUpdateDto> Update(UserUpdateDto input);
        Task StopStaff(string userId);
        Task ActiveStaff(string userId);
    }
}
