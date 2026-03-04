using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.DataConfiguration
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        private readonly IPasswordHasher<ApplicationUser> passwordHasher;

        public UserConfiguration(IPasswordHasher<ApplicationUser> passwordHasher)
        {
            this.passwordHasher = passwordHasher;
        }

        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("Users");

            ApplicationUser user = new ApplicationUser()
            {
                Id = "b74ddd14-6340-4840-95c2-db12554843e5",
                UserName = "admin",
                FullName="admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@default.com",
                NormalizedEmail = "ADMIN@DEFAULT.COM",
                LockoutEnabled = false,
                PhoneNumber = "01127274227",
                IsActive = true,
                Type=Core.Global.Enum.UserTypeEnum.Admin,
                //PasswordHash = passwordHasher.HashPassword(null, "admin123"),
                PasswordHash = "AQAAAAEAACcQAAAAEPxz5ngaLbM/vpB2Qbgxlmdz/JyIQE3xkKn9nPKv2LR2EhiGlt5mnQDJ2+SyYgX4OQ==",
                SecurityStamp = "86e94f96-8995-4181-88e6-693df7c2bcfd",
                ConcurrencyStamp = "023eeac9-72a3-4e9d-bc8e-29ae4e2fcb68",
            };


            builder.HasData
            (
                user
            );
        }
    }

}
