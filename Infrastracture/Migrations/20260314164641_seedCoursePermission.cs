using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class seedCoursePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ClubId",
                table: "Subscriptions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CategoryName", "Desc", "Name", "Show" },
                values: new object[,]
                {
                    { 26L, "Subscriptions", "Subscription", "Subscription", true },
                    { 27L, "Subscriptions", "Subscription.Create", "Subscription.Create", true },
                    { 28L, "Subscriptions", "Subscription.Update", "Subscription.Update", true },
                    { 29L, "Subscriptions", "Subscription.Delete", "Subscription.Delete", true },
                    { 30L, "Players", "Player", "Player", true },
                    { 31L, "Players", "Player.Create", "Player.Create", true },
                    { 32L, "Players", "Player.Update", "Player.Update", true },
                    { 33L, "Players", "Player.Delete", "Player.Delete", true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_ClubId",
                table: "Subscriptions",
                column: "ClubId");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_Clubs_ClubId",
                table: "Subscriptions",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_Clubs_ClubId",
                table: "Subscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Subscriptions_ClubId",
                table: "Subscriptions");

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 33L);

            migrationBuilder.DropColumn(
                name: "ClubId",
                table: "Subscriptions");
        }
    }
}
