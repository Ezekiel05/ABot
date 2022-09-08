using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class AddIntentForeignKeyInPatternAndResponseModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Responses_IntentId",
                table: "Responses",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Patterns_IntentId",
                table: "Patterns",
                column: "IntentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Patterns_Intents_IntentId",
                table: "Patterns",
                column: "IntentId",
                principalTable: "Intents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Responses_Intents_IntentId",
                table: "Responses",
                column: "IntentId",
                principalTable: "Intents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Patterns_Intents_IntentId",
                table: "Patterns");

            migrationBuilder.DropForeignKey(
                name: "FK_Responses_Intents_IntentId",
                table: "Responses");

            migrationBuilder.DropIndex(
                name: "IX_Responses_IntentId",
                table: "Responses");

            migrationBuilder.DropIndex(
                name: "IX_Patterns_IntentId",
                table: "Patterns");
        }
    }
}
