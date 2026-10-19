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
    public class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.ToTable("Roles");
            builder.HasData
            (
                new ApplicationRole()
                {
                    Id = "fab4fac1-c546-41de-aebc-a14da6895711",
                    Name = "Admin",
                    ConcurrencyStamp = "1",
                    NormalizedName = "Admin",
                    IsAdmin = true
                },
                new ApplicationRole()
                {
                    Id = "fab4fac2-c546-41de-aebc-a14da6895711",
                    Name = "Player",
                    ConcurrencyStamp = "2",
                    NormalizedName = "Player",
                    IsAdmin = false
                },
                new ApplicationRole()
                {
                    Id = "2829aaea-7a9a-4f92-90f6-46d269e3f34e",
                    Name = "Staff",
                    ConcurrencyStamp = "3",
                    NormalizedName = "Staff",
                    IsAdmin = false,
                    IsShared=true
                },
                new ApplicationRole()
                {
                    Id = "8483c6c2-ba0b-4b23-8f1d-90937643c715",
                    Name = "ClubManager",
                    ConcurrencyStamp = "4",
                    NormalizedName = "ClubManager",
                    IsAdmin = false,
                },
                new ApplicationRole()
                {
                    Id = "ff7195a5-9a71-48d6-9678-6e40109716c0",
                    Name = "Parent",
                    ConcurrencyStamp = "5",
                    NormalizedName = "Parent",
                    IsAdmin = false,
                }

            );
        }
    }
}
