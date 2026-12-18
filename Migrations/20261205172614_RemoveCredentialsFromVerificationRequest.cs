using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261205172614_RemoveCredentialsFromVerificationRequest : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Credentials",
            table: "VerificationRequests");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Credentials",
            table: "VerificationRequests",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);
    }
}
