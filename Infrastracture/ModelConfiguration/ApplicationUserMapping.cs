using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwimGo.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.ModelConfiguration
{
    public class ApplicationUserMapping : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable(name: "Users");
            builder
               .HasMany(u => u.UserRoles)
               .WithMany(r => r.Users)
               .UsingEntity<IdentityUserRole<string>>(
                   userRole => userRole.HasOne<ApplicationRole>()
                       .WithMany()
                       .HasForeignKey(ur => ur.RoleId)
                       .IsRequired(),
                   userRole => userRole.HasOne<ApplicationUser>()
                       .WithMany()
                       .HasForeignKey(ur => ur.UserId)
                       .IsRequired()
               );

            //Fix IdentityTablesIndexes
            builder.Metadata.RemoveIndex(new[] { builder.Property(u => u.NormalizedUserName).Metadata });
            builder.HasIndex(u => new { u.NormalizedUserName}).HasDatabaseName("UserNameIndex").IsUnique();

            builder.Metadata.RemoveIndex(new[] { builder.Property(u => u.NormalizedEmail).Metadata });
            builder.HasIndex(u => new { u.NormalizedEmail }).HasDatabaseName("EmailIndex").IsUnique();


        }
    }
}
