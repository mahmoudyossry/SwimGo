using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.Entities.Authorization;
using SwimGo.Core.Global;
using SwimGo.Core.Dto;
using SwimGo.Core.IDto;
using SwimGo.Core.Global.Enum;
using Newtonsoft.Json.Linq;
using System.Net.NetworkInformation;
using SwimGo.Core.Helper;

namespace SwimGo.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //****GLOBAL WORNNIN FOR NAVIGATION PROPERTIES****
            //1- SHOULD NOT ACCESS ANY NAVIGATION PROPERTY WHEN MAPPING FROM DTO TO ENTITY,
            //   OTHERWISE IT WILL CREATE NEW RECORD FOR NAVIGATION ENTITY IN SAVING
            //2- SHOULD NOT USE .ReverseMap() BUT ONLY FOR SIMPLE ENTITY WITHOUT NAVIGATION PROPERTIES FOR THE SAME REASON
            //3- b

            //identity user

            CreateMap<UserDto, ApplicationUser>()
                .ForMember(m => m.UserRoles, op => op.Ignore())
                .ForMember(m => m.Id, op => op.Ignore());

            CreateMap<ApplicationUser, UserDto>()
                .ForMember(d => d.ClubName, o => o.MapFrom(s => string.Join(",",s.UserClubs.Select(c=>c.Club.Name))))
                .ForMember(d=> d.TypeName, o => o.MapFrom(s => Enum.GetName(typeof(UserTypeEnum), s.Type)))
                .ForMember(d=> d.UserRoleName, o => o.MapFrom(s =>string.Join(",", s.UserRoles.Select(r => r.Name))));
            CreateMap<ApplicationUser, UserAllDto>()
                .ForMember(d => d.ClubName, o => o.MapFrom(s =>s.UserClubs.Count()>0? string.Join(",", s.UserClubs.Select(c => c.Club.Name)):"--"))
                .ForMember(d => d.TypeName, o => o.MapFrom(s => Enum.GetName(typeof(UserTypeEnum), s.Type)));
                
            CreateMap<UserUpdateDto, ApplicationUser>()
                .ForMember(m => m.UserRoles, op => op.Ignore())
                .ForMember(m => m.Id, op => op.Ignore());

            CreateMap<ApplicationUser, UserUpdateDto>();

            CreateMap<UserClub, UserClubDto>()
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club == null ? "--" : s.Club.Name));
            CreateMap<UserClubDto, UserClub>();

            //identity userRoles
            CreateMap<IdentityUserRole<string>, UserRoleDto>().ReverseMap();

            CreateMap<ApplicationRole, UserRoleDto>()
                .ForMember(m => m.RoleId, op => op.MapFrom(mp => mp.Id))
                .ForMember(m => m.RoleName, op => op.MapFrom(mp => mp.Name))
                .ReverseMap();

            //identity role
            CreateMap<RoleDto, ApplicationRole>()
                .ForMember(m => m.Id, op => op.Ignore())
                .ForMember(m => m.RolePermissions, op => op.Ignore())
                ;
            CreateMap<ApplicationRole, RoleDto>();

            CreateMap<RolePermissionDto, RolePermission>();
            CreateMap<RolePermission, RolePermissionDto>();

          
            CreateMap<Permission, PermissionDto>().ReverseMap();
            //SessionDto
            CreateMap<ApplicationUser, SessionDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest=>dest.IsAdmin,opt=>opt.MapFrom(src=>src.UserRoles.Any(r=>r.IsAdmin==true)));

            CreateMap<NotificationDto, Notification>().ReverseMap();

            CreateMap<Club, ClubDto>();
            CreateMap<ClubDto, Club>();
            CreateMap<ClubDayoff, ClubDayoffDto>().ReverseMap();

            CreateMap<Coach, CoachDto>()
                .ForMember(d=>d.ClubName,o=>o.MapFrom(s=>s.Club.Name));
            CreateMap<CoachDto, Coach>()
                .ForMember(x => x.Courses, opt => opt.Ignore());


            CreateMap<Course, CourseDto>();
            CreateMap<CourseDto, Course>();
        }
    }
}
