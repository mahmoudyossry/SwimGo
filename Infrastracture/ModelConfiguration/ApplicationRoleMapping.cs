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
    public class ApplicationRoleMapping : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.ToTable(name: "Roles");

            //Fix IdentityTablesIndexes
            builder.Metadata.RemoveIndex(new[] { builder.Property(u => u.NormalizedName).Metadata });
            builder.HasIndex(u => new { u.NormalizedName}).HasDatabaseName("RoleNameIndex").IsUnique();

        }
    }
}