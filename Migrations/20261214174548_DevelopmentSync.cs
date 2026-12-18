using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261214174548_DevelopmentSync : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ScheduleDaysMask",
            table: "TutoringRequests",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<TimeSpan>(
            name: "ScheduleEnd",
            table: "TutoringRequests",
            type: "time",
            nullable: true);

        migrationBuilder.AddColumn<TimeSpan>(
            name: "ScheduleStart",
            table: "TutoringRequests",
            type: "time",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ScheduleDaysMask",
            table: "TutoringRequests");

        migrationBuilder.DropColumn(
            name: "ScheduleEnd",
            table: "TutoringRequests");

        migrationBuilder.DropColumn(
            name: "ScheduleStart",
            table: "TutoringRequests");
    }
}
