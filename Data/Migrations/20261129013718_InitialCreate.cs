using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Data.Migrations;

/// <inheritdoc />
public partial class _20261129013718_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Bio",
            table: "AspNetUsers",
            type: "nvarchar(1000)",
            maxLength: 1000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Course",
            table: "AspNetUsers",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTime>(
            name: "CreatedAt",
            table: "AspNetUsers",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "AspNetUsers",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Gender",
            table: "AspNetUsers",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "Gpa",
            table: "AspNetUsers",
            type: "decimal(18,2)",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsVerified",
            table: "AspNetUsers",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Section",
            table: "AspNetUsers",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "TermsAcceptedAt",
            table: "AspNetUsers",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<byte>(
            name: "YearLevel",
            table: "AspNetUsers",
            type: "tinyint",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Subjects",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Subjects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserSubjects",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                SubjectId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSubjects", x => new { x.UserId, x.SubjectId });
                table.ForeignKey(
                    name: "FK_UserSubjects_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserSubjects_Subjects_SubjectId",
                    column: x => x.SubjectId,
                    principalTable: "Subjects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_UserSubjects_SubjectId",
            table: "UserSubjects",
            column: "SubjectId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UserSubjects");

        migrationBuilder.DropTable(
            name: "Subjects");

        migrationBuilder.DropColumn(
            name: "Bio",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Course",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "CreatedAt",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "FullName",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Gender",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Gpa",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "IsVerified",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "Section",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "TermsAcceptedAt",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "YearLevel",
            table: "AspNetUsers");
    }
}
