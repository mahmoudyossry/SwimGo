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
    public interface IAuthenticateService
    {
        Task<object> Login(LoginDto model);
        Task<object> AppLogin(LoginDto model);
    }
}
