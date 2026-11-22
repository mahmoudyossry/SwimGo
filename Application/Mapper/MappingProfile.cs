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
            CreateMap<DateTime, DateOnly>()
                .ConvertUsing(src => DateOnly.FromDateTime(src));
            CreateMap<DateOnly, DateTime>()
                .ConvertUsing(src => src.ToDateTime(TimeOnly.MinValue));

            CreateMap<DateTime, TimeOnly>()
                .ConvertUsing(src => TimeOnly.FromDateTime(src));
            CreateMap<TimeOnly, DateTime>()
                .ConvertUsing(src => new DateOnly(2000, 1, 1).ToDateTime(src));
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
            CreateMap<RolePermission, RolePermissionDto>()
                .ForMember(d=>d.PermissionName,o=>o.MapFrom(s=> s.Permission.Name ?? s.PermissionName));

          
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
            CreateMap<ClubDto, Club>()
                .ForMember(d => d.DiscountPassword, o => o.Ignore())
                .ForMember(d => d.DiscountPasswordExpiry, o => o.Ignore())
                .ForMember(x => x.UserClubs, opt => opt.Ignore())
                .ForMember(x => x.ClubDaysoff, opt => opt.Ignore())
                .ForMember(x => x.ClubCourseDays, opt => opt.Ignore())
                .ForMember(x => x.Levels, opt => opt.Ignore())
                .ForMember(x => x.AgeGroups, opt => opt.Ignore())
                .ForMember(x => x.CourseTypes, opt => opt.Ignore());
            CreateMap<ClubCourseDays, ClubCourseDaysDto>().ReverseMap();
            CreateMap<ClubDayoff, ClubDayoffDto>().ReverseMap();

            CreateMap<Coach, CoachDto>()
                .ForMember(d=>d.ClubName,o=>o.MapFrom(s=>s.Club.Name));
            CreateMap<CoachDto, Coach>()
                .ForMember(x => x.Courses, opt => opt.Ignore());
            CreateMap<Coach, SubCoachDto>();

            CreateMap<CoachCard, CoachCardDto>()
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club.Name))
                .ForMember(d => d.CoachName, o => o.MapFrom(s => s.Coach == null ? s.CoachName: s.Coach.FullName))
                .ForMember(d => d.CoachPhone, o => o.MapFrom(s => s.Coach == null? s.CoachPhone: s.Coach.Phone))
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club.Name))
                .ForMember(d => d.CourseTypeName, o => o.MapFrom(s => s.CourseType.Name));
            CreateMap<CoachCardDto, CoachCard>()
                .ForMember(x => x.Payments, opt => opt.Ignore())
                .ForMember(x => x.CoachCardAttendances, opt => opt.Ignore());
            CreateMap<CoachCardAttendance, CoachCardAttendanceDto>();
            CreateMap<CoachCardAttendanceDto, CoachCardAttendance>()
                .ForMember(x => x.CreateUserName, opt => opt.Ignore())
                .ForMember(x => x.CreateDate, opt => opt.Ignore());

            CreateMap<RentLane, RentLaneDto>()
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club.Name))
                .ForMember(d => d.CoachName, o => o.MapFrom(s => s.Coach == null ? s.CoachName : s.Coach.FullName))
                .ForMember(d => d.CoachPhone, o => o.MapFrom(s => s.Coach == null ? s.CoachPhone : s.Coach.Phone))
                .ForMember(d => d.CourseTypeName, o => o.MapFrom(s => s.CourseType.Name));
            CreateMap<RentLaneDto, RentLane>()
                .ForMember(x => x.Payments, opt => opt.Ignore())
                .ForMember(x => x.RentLaneDays, opt => opt.Ignore());
            CreateMap<RentLaneDay, RentLaneDayDto>().ReverseMap();
            CreateMap<Player, PlayerDto>();
            CreateMap<PlayerDto, Player>()
                .ForMember(x => x.PlayerClubs, opt => opt.Ignore())
                .ForMember(x => x.Subscriptions, opt => opt.Ignore());
            CreateMap<Player, SubPlayerDto>();
            CreateMap<PlayerCreateDto, Player>();
            CreateMap<Parent, ParentDto>();
            CreateMap<ParentDto, Parent>();
            CreateMap<PlayerDto, ParentPlayerDto>();
            CreateMap<Player, ParentPlayerDto>();
            CreateMap<PlayerClub, PlayerClubDto>()
                .ForMember(x=>x.ClubName,o=>o.MapFrom(s=>s.Club.Name));


            CreateMap<Course, CourseDto>()
                .ForMember(d => d.Level, o => o.MapFrom(s => s.LevelId))
                .ForMember(d => d.CoachName, o => o.MapFrom(s => s.Coach.FullName))
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club.Name));
            CreateMap<CourseDto, Course>()
                .ForMember(d => d.LevelId, o => o.MapFrom(s => s.Level))
                .ForMember(d => d.Level, o => o.Ignore())
                .ForMember(d => d.Subscriptions, o => o.Ignore());
                //.ForMember(d => d.CourseSchedule, o => o.Ignore());
            CreateMap<CourseSchedule, CourseScheduleDto>().ReverseMap();
            CreateMap<CoursePricePlan, CoursePricePlanDto>().ReverseMap();
            CreateMap<CourseDayOff, CourseDayOffDto>().ReverseMap();


            CreateMap<Subscription, SubscriptionDto>()
                .ForMember(d => d.Coach, o => o.MapFrom(s => s.Course.Coach))
                .ForMember(d => d.CourseName, o => o.MapFrom(s => s.Course.Name))
                .ForMember(d => d.PlayerName, o => o.MapFrom(s => s.Player.FullName))
                .ForMember(d => d.CourseTypeName, o => o.MapFrom(s => s.CourseType.Name))
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club.Name));
            CreateMap<SubscriptionDto, Subscription>()
                .ForMember(d => d.CreateDate, o => o.Ignore())
                .ForMember(d => d.Player, o => o.Ignore())
                .ForMember(d => d.IsCourseChanged, o => o.Ignore());
            CreateMap<SubscriptionSchedule, SubscriptionScheduleDto>().ReverseMap();
            CreateMap<SubscriptionSession, SubscriptionSessionDto>();
            CreateMap<SubscriptionSessionDto, SubscriptionSession>()
                .ForMember(dest => dest.PlayerId, opt => opt.Ignore())
                .ForMember(dest => dest.Player, opt => opt.Ignore());

            CreateMap<Payment, PaymentDto>()
                .ForMember(d => d.CourseTypeName, o => o.MapFrom(s => s.CourseType.Name))
                .ForMember(d=>d.PlayerName,o=>o.MapFrom(s=>s.Subscription.Player.FullName));
            CreateMap<PaymentDto, Payment>()
                .ForMember(d=>d.CreateUser,o=>o.Ignore())
                .ForMember(d=>d.CreateDate,o=>o.Ignore());

            CreateMap<Conversation, ConversationDto>()
                .ForMember(d => d.ClubName, o => o.MapFrom(s => s.Club.Name ?? "--"))
                .ForMember(d => d.SenderName, o => o.MapFrom(s => s.SenderUser.FullName ?? "--"))
                .ForMember(d => d.SenderPhone, o => o.MapFrom(s => s.SenderUser.PhoneNumber ?? "--"));
            CreateMap<ConversationDto, Conversation>()
                .ForMember(d=>d.CreateUser,o=>o.Ignore())
                .ForMember(d=>d.LastMessageAt,o=>o.Ignore())
                .ForMember(d=>d.CreateDate,o=>o.Ignore());

            CreateMap<ConversationMessage, ConversationMessageDto>()
                .ForMember(d => d.SenderUserName, o => o.MapFrom(s => s.SenderUser.FullName))
                .ForMember(d => d.SenderUserPhone, o => o.MapFrom(s => s.SenderUser.PhoneNumber));
            CreateMap<ConversationMessageDto, ConversationMessage>()
                .ForMember(d=>d.CreateUser,o=>o.Ignore())
                .ForMember(d=>d.SentAt,o=>o.Ignore())
                .ForMember(d=>d.IsFromClub,o=>o.Ignore())
                .ForMember(d=>d.ConversationId,o=>o.Ignore())
                .ForMember(d=>d.CreateDate,o=>o.Ignore());

            CreateMap<Level, LevelDto>();
            CreateMap<LevelDto, Level>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.ClubId, opt => opt.Ignore());
            CreateMap<CourseType, CourseTypeDto>();
            CreateMap<CourseTypeDto, CourseType>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.ClubId, opt => opt.Ignore()); 
            CreateMap<AgeGroup, AgeGroupDto>();
            CreateMap<AgeGroupDto, AgeGroup>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.ClubId, opt => opt.Ignore());
        }
    }
}
