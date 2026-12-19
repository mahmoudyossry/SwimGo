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
    public interface IPlayerService : IService<Player, PlayerDto, PlayerCreateDto, PlayerDto,PlayerDto>
    {
        Task<bool> IsPhoneExists(long clubId, string phone);
        Task<bool> UpgradeLevel(ChangeSkillLevelDto input);
        Task<ParentDto> GetParentByPhone(string phone);
        Task<ParentDto> CreateParent(ParentDto input);
        Task<PlayerDto> GetPlayerClubs(long id);
        Task<List<PlayerDto>> GetAllLastMonthActive(long? courseId);
        Task<PlayerDto> GetPlayerByPhone(string phone);
        Task<List<PlayerDto>> GetMyChildren();
        Task NotifyPlayer(long playerId, string title, string body, string route);
    }
}
