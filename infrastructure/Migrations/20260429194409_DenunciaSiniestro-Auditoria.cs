using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaSiniestroAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "DenunciaInstancia",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "DenunciaInstancia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "DenunciaInstancia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "DenunciaInstancia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "DenunciaInstancia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "DenunciaInstancia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "DenunciaInstancia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SRTPolizasHistorial_SRTPolizaInterno",
                table: "SRTPolizasHistorial",
                column: "SRTPolizaInterno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SRTPolizasHistorial_SRTPolizaInterno",
                table: "SRTPolizasHistorial");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "DenunciaInstancia");
        }
    }
}
