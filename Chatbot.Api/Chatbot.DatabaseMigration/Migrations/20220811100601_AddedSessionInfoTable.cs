using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Chatbot.DatabaseMigration.Migrations
{
    public partial class AddedSessionInfoTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Messages");

            migrationBuilder.AddColumn<Guid>(
                name: "SessionInfoId",
                table: "Messages",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SessionInfos",
                columns: table => new
                {
                    SessionId = table.Column<Guid>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    Expiration = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionInfos", x => x.SessionId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SessionInfos");

            migrationBuilder.DropColumn(
                name: "SessionInfoId",
                table: "Messages");

            migrationBuilder.AddColumn<string>(
                name: "StudentId",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
