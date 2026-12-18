using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261211130633_MoveAdminNoteToTickets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AdminNote",
            table: "TicketAttachments");

        migrationBuilder.AddColumn<string>(
            name: "AdminNote",
            table: "SupportTickets",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AdminNote",
            table: "SupportTickets");

        migrationBuilder.AddColumn<string>(
            name: "AdminNote",
            table: "TicketAttachments",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);
    }
}
