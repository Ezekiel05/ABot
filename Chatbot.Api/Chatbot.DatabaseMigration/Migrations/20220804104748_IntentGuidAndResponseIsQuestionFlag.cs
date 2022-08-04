using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class IntentGuidAndResponseIsQuestionFlag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsQuestion",
                table: "ResponseContents",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "Intents",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsQuestion",
                table: "ResponseContents");

            migrationBuilder.DropColumn(
                name: "Guid",
                table: "Intents");
        }
    }
}
