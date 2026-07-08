using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SwimGo.Application.Dto;
using SwimGo.Application.Mapper;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Entities;
using SwimGo.Core.Global;
using SwimGo.Core.Global.Enum;
using SwimGo.Core.Helper;
using SwimGo.Core.Repositories;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Application.Services
{
    public class AuthenticateService : IAuthenticateService
    {
        private readonly IMapper mapper;
        private readonly ApplicationUserManager userManager;
        private readonly GlobalInfo globalInfo;
        private readonly IUnitOfWork unitOfWork;
        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly AppSettingsConfiguration settings;
        private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;

        public AuthenticateService(
            IMapper mapper,
            ApplicationUserManager userManager,
            GlobalInfo globalInfo,
            IUnitOfWork unitOfWork,
            RoleManager<ApplicationRole> roleManager,
            AppSettingsConfiguration settings
            , IUserRoleRepository<IdentityUserRole<string>> userRole)
        {
            this.mapper = mapper;
            this.userManager = userManager;
            this.globalInfo = globalInfo;
            this.unitOfWork = unitOfWork;
            this.roleManager = roleManager;
            this.settings = settings;
            this.userRole = userRole;
        }

        public async Task<object> Login(LoginDto model)
        {
            var user = await userManager.Users.Include(x=>x.UserClubs)
                .FirstOrDefaultAsync(x => x.PhoneNumber == model.PhoneNumber && !x.IsDeleted
                                            && x.IsActive );

            if (user != null && await userManager.CheckPasswordAsync(user, model.Password))
            {
                globalInfo.UserId = user.Id.ToString();
                globalInfo.UserName = user.UserName;
                globalInfo.Type = user.Type;
                var userRoles = await userManager.GetRolesAsync(user);
                if(user.Type == UserTypeEnum.Player)
                {
                    var player = await unitOfWork.Player.GetPlayerByUserId(user.Id);
                    if (player != null)
                    {
                        globalInfo.AccountUserId = player.Id;
                    }
                }
                else if(user.Type == UserTypeEnum.Parent)
                {
                    var parent = await unitOfWork.Player.GetParentByUserId(user.Id);
                    if (parent != null)
                    {
                        globalInfo.AccountUserId = parent.Id;
                    }
                }

                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim("userId",user.Id.ToString()),
                    new Claim("type",user.Type.ToString()),
                    new Claim("securityStamp", user.SecurityStamp),
                    new Claim("assignedclubs", JsonConvert.SerializeObject(user.UserClubs.Select(x=>x.ClubId))),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };
                if(globalInfo.AccountUserId.HasValue)
                {
                    authClaims.Add(new Claim("accountUserId", globalInfo.AccountUserId.Value.ToString()));
                }
                foreach (var userRole in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                }

                var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.JWT.SecretKey));

                DateTime expires = EgyptDateTime.GetCurrentEgDateTime().AddMonths(9);

                var token = new JwtSecurityToken(
                    issuer: settings.JWT.Issuer,
                    audience: settings.JWT.Audience,
                    expires: expires,
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                    );

                return new TokenDto
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    Expiration = token.ValidTo
                };
            }

            throw new AppException(ExceptionEnum.WrongCredentials);
        }

    }


    public class TokenDto
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }
}
