using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class ModifiedIntentAndResponsesTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Responses_Intents_IntentId",
                table: "Responses");

            migrationBuilder.DropIndex(
                name: "IX_Responses_IntentId",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "ResponseText",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "Patterns",
                table: "Intents");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResponseText",
                table: "Responses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Patterns",
                table: "Intents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Responses_IntentId",
                table: "Responses",
                column: "IntentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Responses_Intents_IntentId",
                table: "Responses",
                column: "IntentId",
                principalTable: "Intents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
