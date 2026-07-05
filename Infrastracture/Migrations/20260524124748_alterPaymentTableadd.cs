using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class alterPaymentTableadd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Clubs_ClubId",
                table: "Payments");

            migrationBuilder.AlterColumn<long>(
                name: "ClubId",
                table: "Payments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Clubs_ClubId",
                table: "Payments",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Clubs_ClubId",
                table: "Payments");

            migrationBuilder.AlterColumn<long>(
                name: "ClubId",
                table: "Payments",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Clubs_ClubId",
                table: "Payments",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id");
        }
    }
}
