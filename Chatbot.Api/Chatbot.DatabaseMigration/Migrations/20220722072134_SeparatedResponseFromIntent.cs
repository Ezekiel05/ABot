using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class SeparatedResponseFromIntent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Response_Intents_IntentId",
                table: "Response");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Response",
                table: "Response");

            migrationBuilder.RenameTable(
                name: "Response",
                newName: "Responses");

            migrationBuilder.RenameIndex(
                name: "IX_Response_IntentId",
                table: "Responses",
                newName: "IX_Responses_IntentId");

            migrationBuilder.AlterColumn<int>(
                name: "IntentId",
                table: "Responses",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Responses",
                table: "Responses",
                column: "Id");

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
                name: "FK_Responses_Intents_IntentId",
                table: "Responses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Responses",
                table: "Responses");

            migrationBuilder.RenameTable(
                name: "Responses",
                newName: "Response");

            migrationBuilder.RenameIndex(
                name: "IX_Responses_IntentId",
                table: "Response",
                newName: "IX_Response_IntentId");

            migrationBuilder.AlterColumn<int>(
                name: "IntentId",
                table: "Response",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Response",
                table: "Response",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Response_Intents_IntentId",
                table: "Response",
                column: "IntentId",
                principalTable: "Intents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
