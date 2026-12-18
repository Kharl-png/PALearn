using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261217112832_AddChatAttachments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AttachmentName",
            table: "Messages",
            type: "nvarchar(255)",
            maxLength: 255,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "AttachmentPath",
            table: "Messages",
            type: "nvarchar(260)",
            maxLength: 260,
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "AttachmentSize",
            table: "Messages",
            type: "bigint",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AttachmentName",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "AttachmentPath",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "AttachmentSize",
            table: "Messages");
    }
}
