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
    public interface IClubService : IService<Club,ClubDto,ClubDto>
    {
        Task UpdateDiscountPassword(long clubId, string password, DateTime expireDate);

    }
}
