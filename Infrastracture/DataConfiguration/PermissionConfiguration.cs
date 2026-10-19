using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwimGo.Core.Entities.Authorization;

namespace SwimGo.Infrastructure.DataConfiguration
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");
            builder.HasData
            (
               new Permission()
               {
                   Id = 1,
                   Name = "Role",
                   Desc = "Role",
                   CategoryName = "Auth",
                   Show = true
               },
                new Permission()
                {
                    Id = 2,
                    Name = "Role.Create",
                    Desc = "Role.Create",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 3,
                    Name = "Role.Delete",
                    Desc = "Role.Delete",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 4,
                    Name = "Role.Update",
                    Desc = "Role.Update",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 5,
                    Name = "User",
                    Desc = "User",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 6,
                    Name = "User.Create",
                    Desc = "User.Create",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 7,
                    Name = "User.Update",
                    Desc = "User.Update",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 8,
                    Name = "User.Delete",
                    Desc = "User.Delete",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 9,
                    Name = "User.Stop",
                    Desc = "User.Stop",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 10,
                    Name = "User.Active",
                    Desc = "User.Active",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 11,
                    Name = "User.GeneratePassword",
                    Desc = "User.GeneratePassword",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 12,
                    Name = "Staff",
                    Desc = "Staff",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 13,
                    Name = "Staff.Create",
                    Desc = "Staff.Create",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 14,
                    Name = "Staff.Update",
                    Desc = "Staff.Update",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 15,
                    Name = "Staff.Delete",
                    Desc = "Staff.Delete",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 16,
                    Name = "Staff.Stop",
                    Desc = "Staff.Stop",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 17,
                    Name = "Staff.Active",
                    Desc = "Staff.Active",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 18,
                    Name = "Club",
                    Desc = "Club",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 19,
                    Name = "Club.Create",
                    Desc = "Club.Create",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 20,
                    Name = "Club.Update",
                    Desc = "Club.Update",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 21,
                    Name = "Club.Delete",
                    Desc = "Club.Delete",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 22,
                    Name = "Coach",
                    Desc = "Coach",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 23,
                    Name = "Coach.Create",
                    Desc = "Coach.Create",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 24,
                    Name = "Coach.Update",
                    Desc = "Coach.Update",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 25,
                    Name = "Coach.Delete",
                    Desc = "Coach.Delete",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 26,
                    Name = "Subscription",
                    Desc = "Subscription",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 27,
                    Name = "Subscription.Create",
                    Desc = "Subscription.Create",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 28,
                    Name = "Subscription.Update",
                    Desc = "Subscription.Update",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 29,
                    Name = "Subscription.Delete",
                    Desc = "Subscription.Delete",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 30,
                    Name = "Player",
                    Desc = "Player",
                    CategoryName = "Players",
                    Show = true
                },
                new Permission()
                {
                    Id = 31,
                    Name = "Player.Create",
                    Desc = "Player.Create",
                    CategoryName = "Players",
                    Show = true
                },
                new Permission()
                {
                    Id = 32,
                    Name = "Player.Update",
                    Desc = "Player.Update",
                    CategoryName = "Players",
                    Show = true
                },
                new Permission()
                {
                    Id = 33,
                    Name = "Player.Delete",
                    Desc = "Player.Delete",
                    CategoryName = "Players",
                    Show = true
                },
                new Permission()
                {
                    Id = 34,
                    Name = "Course",
                    Desc = "Course",
                    CategoryName = "Courses",
                    Show = true
                },
                new Permission()
                {
                    Id = 35,
                    Name = "Course.Create",
                    Desc = "Course.Create",
                    CategoryName = "Courses",
                    Show = true
                },
                new Permission()
                {
                    Id = 36,
                    Name = "Course.Update",
                    Desc = "Course.Update",
                    CategoryName = "Courses",
                    Show = true
                },
                new Permission()
                {
                    Id = 37,
                    Name = "Course.Delete",
                    Desc = "Course.Delete",
                    CategoryName = "Courses",
                    Show = true
                },
                new Permission()
                {
                    Id = 38,
                    Name = "Payment",
                    Desc = "Payment",
                    CategoryName = "Payments",
                    Show = true
                },
                new Permission()
                {
                    Id = 39,
                    Name = "Subscription.PayRemain",
                    Desc = "Subscription.PayRemain",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 40,
                    Name = "Subscription.Cancel",
                    Desc = "Subscription.Cancel",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 41,
                    Name = "Subscription.TransferCourse",
                    Desc = "Subscription.TransferCourse",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 42,
                    Name = "Subscription.TakeAttendance",
                    Desc = "Subscription.TakeAttendance",
                    CategoryName = "Subscriptions",
                    Show = true
                },
                new Permission()
                {
                    Id = 43,
                    Name = "Club.UpdateDiscountPassword",
                    Desc = "Club.UpdateDiscountPassword",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 44,
                    Name = "CoachCard",
                    Desc = "CoachCard",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 45,
                    Name = "CoachCard.Create",
                    Desc = "CoachCard.Create",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 46,
                    Name = "CoachCard.TakeCardAttendance",
                    Desc = "CoachCard.TakeCardAttendance",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 47,
                    Name = "RentLane",
                    Desc = "RentLane",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 48,
                    Name = "RentLane.Create",
                    Desc = "RentLane.Create",
                    CategoryName = "Coaches",
                    Show = true
                },
                new Permission()
                {
                    Id = 49,
                    Name = "Dashboard",
                    Desc = "Dashboard",
                    CategoryName = "Dashboard",
                    Show = true
                },
                new Permission()
                {
                    Id = 50,
                    Name = "Payment.AddExpenses",
                    Desc = "Payment.AddExpenses",
                    CategoryName = "Payments",
                    Show = true
                },
                new Permission()
                {
                    Id = 51,
                    Name = "Conversation",
                    Desc = "Conversation",
                    CategoryName = "Conversation",
                    Show = true
                },
                new Permission()
                {
                    Id = 52,
                    Name = "Conversation.SendMessage",
                    Desc = "Conversation.SendMessage",
                    CategoryName = "Conversation",
                    Show = true
                }
            );
        }
    }
}