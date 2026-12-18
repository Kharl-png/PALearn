using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261217134843_AddPaymentProofAndMaterials : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Text = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Url = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                IsRead = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
                table.ForeignKey(
                    name: "FK_Notifications_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SessionMaterials",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TransactionId = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                FileSize = table.Column<long>(type: "bigint", nullable: false),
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
            name: "IX_Notifications_UserId_CreatedAt",
            table: "Notifications",
            columns: new[] { "UserId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_SessionMaterials_TransactionId",
            table: "SessionMaterials",
            column: "TransactionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Notifications");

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
    }
}
