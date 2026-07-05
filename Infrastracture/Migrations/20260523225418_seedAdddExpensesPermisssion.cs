using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class seedAdddExpensesPermisssion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CategoryName", "Desc", "Name", "Show" },
                values: new object[] { 50L, "Payments", "Payment.AddExpenses", "Payment.AddExpenses", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 50L);
        }
    }
}
