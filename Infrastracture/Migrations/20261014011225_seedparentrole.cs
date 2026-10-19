using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class seedparentrole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ClubId", "ConcurrencyStamp", "CreateDate", "CreateUser", "CreateUserName", "DeleteUserId", "IsAdmin", "IsDeleted", "IsShared", "Name", "NormalizedName", "UpdateDate", "UpdateUser", "UpdateUserName" },
                values: new object[] { "ff7195a5-9a71-48d6-9678-6e40109716c0", null, "5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, false, false, "Parent", "Parent", null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "ff7195a5-9a71-48d6-9678-6e40109716c0");
        }
    }
}
