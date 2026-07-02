using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SVCCDenunciasAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SVCCDenunciaDetalle",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SVCCDenunciaDetalle",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "SVCCDenunciaDetalle",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "SVCCDenunciaDetalle",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "SVCCDenunciaDetalle",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificacionRegularizacion",
                table: "SVCCDenunciaDetalle",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SVCCDenunciaDetalle",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "SVCCDenunciaDetalle",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SVCCDenuncia",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "SVCCDenuncia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "SVCCDenuncia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "SVCCDenuncia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "SVCCDenuncia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificacionBaja",
                table: "SVCCDenuncia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SVCCDenuncia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "SVCCDenuncia",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "NotificacionRegularizacion",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "NotificacionBaja",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SVCCDenuncia");
        }
    }
}
