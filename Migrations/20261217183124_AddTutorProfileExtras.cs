using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261217183124_AddTutorProfileExtras : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SessionMaterials");

        migrationBuilder.DropColumn(
            name: "ProofPath",
            table: "TransactionPayments");

        migrationBuilder.DropColumn(
            name: "RejectedAt",
            table: "TransactionPayments");

        migrationBuilder.DropColumn(
            name: "RejectionReason",
            table: "TransactionPayments");

        migrationBuilder.AddColumn<string>(
            name: "FacebookUrl",
            table: "AspNetUsers",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "GitHubUrl",
            table: "AspNetUsers",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "LinkedInUrl",
            table: "AspNetUsers",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "WebsiteUrl",
            table: "AspNetUsers",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "TutorAvailabilities",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Day = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Start = table.Column<TimeSpan>(type: "time", nullable: false),
                End = table.Column<TimeSpan>(type: "time", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TutorAvailabilities", x => x.Id);
                table.ForeignKey(
                    name: "FK_TutorAvailabilities_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserSkills",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSkills", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserSkills_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TutorAvailabilities_UserId",
            table: "TutorAvailabilities",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserSkills_UserId_Name",
            table: "UserSkills",
            columns: new[] { "UserId", "Name" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TutorAvailabilities");

        migrationBuilder.DropTable(
            name: "UserSkills");

        migrationBuilder.DropColumn(
            name: "FacebookUrl",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "GitHubUrl",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "LinkedInUrl",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "WebsiteUrl",
            table: "AspNetUsers");

        migrationBuilder.AddColumn<string>(
            name: "ProofPath",
            table: "TransactionPayments",
            type: "nvarchar(260)",
            maxLength: 260,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "RejectedAt",
            table: "TransactionPayments",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "RejectionReason",
            table: "TransactionPayments",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "SessionMaterials",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TransactionId = table.Column<long>(type: "bigint", nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                FileSize = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SessionMaterials", x => x.Id);
                table.ForeignKey(
                    name: "FK_SessionMaterials_TutoringTransactions_TransactionId",
                    column: x => x.TransactionId,
                    principalTable: "TutoringTransactions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SessionMaterials_TransactionId",
            table: "SessionMaterials",
            column: "TransactionId");
    }
}
