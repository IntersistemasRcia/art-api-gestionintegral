using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTPolizaComercializador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SRTPoliza",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SRTPoliza",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "SRTPoliza",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "SRTPoliza",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "SRTPoliza",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SRTPoliza",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "SRTPoliza",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SRTComercializador",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SRTComercializador",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "SRTComercializador",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "SRTComercializador",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "SRTComercializador",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SRTComercializador",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "SRTComercializador",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SRTComercializador");
        }
    }
}
