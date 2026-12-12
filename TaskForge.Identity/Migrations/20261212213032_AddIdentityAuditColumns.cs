using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskForge.Identity.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityAuditColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "TFUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationTime",
                table: "TFUsers",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationTime",
                table: "TFUsers",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedBy",
                table: "TFUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "TFRoles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreationTime",
                table: "TFRoles",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ModificationTime",
                table: "TFRoles",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedBy",
                table: "TFRoles",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TFUsers");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "TFUsers");

            migrationBuilder.DropColumn(
                name: "ModificationTime",
                table: "TFUsers");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "TFUsers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TFRoles");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "TFRoles");

            migrationBuilder.DropColumn(
                name: "ModificationTime",
                table: "TFRoles");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "TFRoles");
        }
    }
}
