using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.Entities;

namespace SwimGo.Infrastructure.DataConfiguration
{
    public class CourseTypeConfiguration : IEntityTypeConfiguration<CourseType>
    {
        public void Configure(EntityTypeBuilder<CourseType> builder)
        {
            builder.ToTable("CourseType");
            builder.HasData
            (
                new CourseType()
                {
                    Id = 1,
                    Name = "كروت مدربين",
                }, new CourseType()
                {
                    Id = 2,
                    Name = "تأجير حارات",
                }, new CourseType()
                {
                    Id = 3,
                    Name = "مصاريف",
                }
            );
        }
    }
}
