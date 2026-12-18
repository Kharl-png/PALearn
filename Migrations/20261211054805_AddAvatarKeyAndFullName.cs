using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261211054805_AddAvatarKeyAndFullName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AvatarKey",
            table: "AspNetUsers",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "AspNetUsers",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "UserBans",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                BannedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                BannedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LiftedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserBans", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserBans_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_UserBans_UserId",
            table: "UserBans",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UserBans");

        migrationBuilder.DropColumn(
            name: "AvatarKey",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "FullName",
            table: "AspNetUsers");
    }
}
