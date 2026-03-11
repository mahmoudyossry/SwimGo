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
    public class CourtTypeConfiguration : IEntityTypeConfiguration<CourtType>
    {
        public void Configure(EntityTypeBuilder<CourtType> builder)
        {
            //builder.ToTable("CourtTypes");
            //builder.HasData
            //(
            //    new CourtType()
            //    {
            //        Id = 1,
            //        NameAr="كرة قدم",
            //        NameEn="Football"
            //    },new CourtType()
            //    {
            //        Id = 2,
            //        NameAr="بادل",
            //        NameEn="Padel"
            //    }
            //);
        }
    }
}
