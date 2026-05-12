using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class seedNewChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCourseChanged",
                table: "Subscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CategoryName", "Desc", "Name", "Show" },
                values: new object[,]
                {
                    { 39L, "Subscriptions", "Subscription.PayRemain", "Subscription.PayRemain", true },
                    { 40L, "Subscriptions", "Subscription.Cancel", "Subscription.Cancel", true },
                    { 41L, "Subscriptions", "Subscription.TransferCourse", "Subscription.TransferCourse", true },
                    { 42L, "Subscriptions", "Subscription.TakeAttendance", "Subscription.TakeAttendance", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 42L);

            migrationBuilder.DropColumn(
                name: "IsCourseChanged",
                table: "Subscriptions");
        }
    }
}
