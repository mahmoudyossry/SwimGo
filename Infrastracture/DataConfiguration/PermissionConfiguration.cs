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
                }
            );
        }
    }
}