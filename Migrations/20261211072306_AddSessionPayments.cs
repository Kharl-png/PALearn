using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261211072306_AddSessionPayments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "RatingComment",
            table: "TutoringTransactions",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "StudentOutcome",
            table: "TutoringTransactions",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "StudentReason",
            table: "TutoringTransactions",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TutorOutcome",
            table: "TutoringTransactions",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TutorReason",
            table: "TutoringTransactions",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "TransactionPayments",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TransactionId = table.Column<long>(type: "bigint", nullable: false),
                Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Amount = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                Method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                RecordedById = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsConfirmed = table.Column<bool>(type: "bit", nullable: false),
                ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TransactionPayments", x => x.Id);
                table.ForeignKey(
                    name: "FK_TransactionPayments_AspNetUsers_RecordedById",
                    column: x => x.RecordedById,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TransactionPayments_TutoringTransactions_TransactionId",
                    column: x => x.TransactionId,
                    principalTable: "TutoringTransactions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TransactionPayments_RecordedById",
            table: "TransactionPayments",
            column: "RecordedById");

        migrationBuilder.CreateIndex(
            name: "IX_TransactionPayments_TransactionId",
            table: "TransactionPayments",
            column: "TransactionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TransactionPayments");

        migrationBuilder.DropColumn(
            name: "RatingComment",
            table: "TutoringTransactions");

        migrationBuilder.DropColumn(
            name: "StudentOutcome",
            table: "TutoringTransactions");

        migrationBuilder.DropColumn(
            name: "StudentReason",
            table: "TutoringTransactions");

        migrationBuilder.DropColumn(
            name: "TutorOutcome",
            table: "TutoringTransactions");

        migrationBuilder.DropColumn(
            name: "TutorReason",
            table: "TutoringTransactions");
    }
}
