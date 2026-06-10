using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class AuditoriaDatos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SVCCDenunciaDetalle",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SVCCDenuncia",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "InteresesEmpleadoresVencimientos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "InteresesEmpleadoresVencimientos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "InteresesEmpleadoresVencimientos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "InteresesEmpleadoresVencimientos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaSiniestro",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaInstancia",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaEstadoTrabajador",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaContactoInicial",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaCanalIngreso",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "Denuncia",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "CertificadosCoberturaLog",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            // Verificar y eliminar tabla InteresesPorMora si existe
            migrationBuilder.Sql(@"
                IF OBJECT_ID('dbo.InteresesPorMora', 'U') IS NOT NULL
                BEGIN
                    DROP TABLE [dbo].[InteresesPorMora]
                END
            ");

            migrationBuilder.CreateTable(
                name: "InteresesPorMora",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaDesde = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaHasta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InteresMensual = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    InteresDiario = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    Norma = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InteresesPorMora", x => x.Interno);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InteresesPorMora");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaEstadoTrabajador");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaCanalIngreso");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "CertificadosCoberturaLog");
        }
    }
}
