using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwimGo.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class alterMessageConversation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLastMessageFromClub",
                table: "Conversation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLastMessageOpened",
                table: "Conversation",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLastMessageFromClub",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "IsLastMessageOpened",
                table: "Conversation");
        }
    }
}
