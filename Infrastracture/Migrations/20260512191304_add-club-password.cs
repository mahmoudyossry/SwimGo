using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class addclubpassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CourseTypeId",
                table: "Subscriptions",
                type: "bigint",
                nullable: false,
                defaultValue: 1L);

            migrationBuilder.AddColumn<long>(
                name: "CourseTypeId",
                table: "Payments",
                type: "bigint",
                nullable: false,
                defaultValue: 1L);

            migrationBuilder.AddColumn<string>(
                name: "WhatsappMessage",
                table: "CourseType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountPassword",
                table: "Clubs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DiscountPasswordExpiry",
                table: "Clubs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsUsingDiscountPassword",
                table: "Clubs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CategoryName", "Desc", "Name", "Show" },
                values: new object[] { 43L, "Clubs", "Club.UpdateDiscountPassword", "Club.UpdateDiscountPassword", true });

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_CourseTypeId",
                table: "Subscriptions",
                column: "CourseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CourseTypeId",
                table: "Payments",
                column: "CourseTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_CourseType_CourseTypeId",
                table: "Payments",
                column: "CourseTypeId",
                principalTable: "CourseType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_CourseType_CourseTypeId",
                table: "Subscriptions",
                column: "CourseTypeId",
                principalTable: "CourseType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_CourseType_CourseTypeId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_CourseType_CourseTypeId",
                table: "Subscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Subscriptions_CourseTypeId",
                table: "Subscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Payments_CourseTypeId",
                table: "Payments");

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 43L);

            migrationBuilder.DropColumn(
                name: "CourseTypeId",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "CourseTypeId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "WhatsappMessage",
                table: "CourseType");

            migrationBuilder.DropColumn(
                name: "DiscountPassword",
                table: "Clubs");

            migrationBuilder.DropColumn(
                name: "DiscountPasswordExpiry",
                table: "Clubs");

            migrationBuilder.DropColumn(
                name: "IsUsingDiscountPassword",
                table: "Clubs");
        }
    }
}
