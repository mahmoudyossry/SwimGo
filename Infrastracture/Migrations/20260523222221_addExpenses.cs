using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class addExpenses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseType_Clubs_ClubId",
                table: "CourseType");

            migrationBuilder.AddColumn<bool>(
                name: "IsExpense",
                table: "Payments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<long>(
                name: "ClubId",
                table: "CourseType",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.InsertData(
                table: "CourseType",
                columns: new[] { "Id", "ClubId", "Name", "WhatsappMessage" },
                values: new object[,]
                {
                    { 1L, null, "كروت مدربين", null },
                    { 2L, null, "تأجير حارات", null },
                    { 3L, null, "مصاريف", null }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_CourseType_Clubs_ClubId",
                table: "CourseType",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseType_Clubs_ClubId",
                table: "CourseType");

            migrationBuilder.DeleteData(
                table: "CourseType",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "CourseType",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "CourseType",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DropColumn(
                name: "IsExpense",
                table: "Payments");

            migrationBuilder.AlterColumn<long>(
                name: "ClubId",
                table: "CourseType",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseType_Clubs_ClubId",
                table: "CourseType",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
