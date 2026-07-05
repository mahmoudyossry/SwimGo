using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class alterCoursePlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoachCard_Coaches_CoachId",
                table: "CoachCard");

            migrationBuilder.DropForeignKey(
                name: "FK_RentLane_Coaches_CoachId",
                table: "RentLane");

            migrationBuilder.AlterColumn<long>(
                name: "CoachId",
                table: "RentLane",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "CoachName",
                table: "RentLane",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoachPhone",
                table: "RentLane",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefaultPlan",
                table: "CoursePricePlan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<long>(
                name: "CoachId",
                table: "CoachCard",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "CoachName",
                table: "CoachCard",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoachPhone",
                table: "CoachCard",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CoachCard_Coaches_CoachId",
                table: "CoachCard",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RentLane_Coaches_CoachId",
                table: "RentLane",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoachCard_Coaches_CoachId",
                table: "CoachCard");

            migrationBuilder.DropForeignKey(
                name: "FK_RentLane_Coaches_CoachId",
                table: "RentLane");

            migrationBuilder.DropColumn(
                name: "CoachName",
                table: "RentLane");

            migrationBuilder.DropColumn(
                name: "CoachPhone",
                table: "RentLane");

            migrationBuilder.DropColumn(
                name: "IsDefaultPlan",
                table: "CoursePricePlan");

            migrationBuilder.DropColumn(
                name: "CoachName",
                table: "CoachCard");

            migrationBuilder.DropColumn(
                name: "CoachPhone",
                table: "CoachCard");

            migrationBuilder.AlterColumn<long>(
                name: "CoachId",
                table: "RentLane",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "CoachId",
                table: "CoachCard",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CoachCard_Coaches_CoachId",
                table: "CoachCard",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RentLane_Coaches_CoachId",
                table: "RentLane",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
