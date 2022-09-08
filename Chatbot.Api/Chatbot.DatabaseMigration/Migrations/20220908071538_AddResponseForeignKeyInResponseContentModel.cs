using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class AddResponseForeignKeyInResponseContentModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ResponseContents_ResponseId",
                table: "ResponseContents",
                column: "ResponseId");

            migrationBuilder.AddForeignKey(
                name: "FK_ResponseContents_Responses_ResponseId",
                table: "ResponseContents",
                column: "ResponseId",
                principalTable: "Responses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResponseContents_Responses_ResponseId",
                table: "ResponseContents");

            migrationBuilder.DropIndex(
                name: "IX_ResponseContents_ResponseId",
                table: "ResponseContents");
        }
    }
}
