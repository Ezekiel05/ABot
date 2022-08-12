using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class MovedIsQuestionFlagToResponseCollection : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsQuestion",
                table: "ResponseContents");

            migrationBuilder.AddColumn<bool>(
                name: "IsQuestion",
                table: "Responses",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsQuestion",
                table: "Responses");

            migrationBuilder.AddColumn<bool>(
                name: "IsQuestion",
                table: "ResponseContents",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
