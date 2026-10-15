using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillScheduleAPI.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectAuditAndSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "active",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "Projects",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "Projects",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "active",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "Projects");
        }
    }
}
