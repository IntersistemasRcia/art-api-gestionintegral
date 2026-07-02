using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class DateOnlyConversion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop indexes that depend on PresentacionFecha
            migrationBuilder.DropIndex(
                name: "SVCC_Pre_PorEmpleadorCUIT",
                table: "SVCC_Presentacion");

            migrationBuilder.DropIndex(
                name: "SVCC_Pre_PorIdMotivo",
                table: "SVCC_Presentacion");

            migrationBuilder.DropIndex(
                name: "SVCC_Pre_PorPresentacionFecha",
                table: "SVCC_Presentacion");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PresentacionFecha",
                table: "SVCC_Presentacion",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FechaInsert",
                table: "SVCC_Presentacion",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ConsolidacionFecha",
                table: "SVCC_Presentacion",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            // Recreate indexes
            migrationBuilder.CreateIndex(
                name: "SVCC_Pre_PorEmpleadorCUIT",
                table: "SVCC_Presentacion",
                column: "EmpleadorCUIT");

            migrationBuilder.CreateIndex(
                name: "SVCC_Pre_PorIdMotivo",
                table: "SVCC_Presentacion",
                column: "IdMotivo");

            migrationBuilder.CreateIndex(
                name: "SVCC_Pre_PorPresentacionFecha",
                table: "SVCC_Presentacion",
                column: "PresentacionFecha");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop indexes before altering columns
            migrationBuilder.DropIndex(
                name: "SVCC_Pre_PorEmpleadorCUIT",
                table: "SVCC_Presentacion");

            migrationBuilder.DropIndex(
                name: "SVCC_Pre_PorIdMotivo",
                table: "SVCC_Presentacion");

            migrationBuilder.DropIndex(
                name: "SVCC_Pre_PorPresentacionFecha",
                table: "SVCC_Presentacion");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "PresentacionFecha",
                table: "SVCC_Presentacion",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FechaInsert",
                table: "SVCC_Presentacion",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ConsolidacionFecha",
                table: "SVCC_Presentacion",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            // Recreate indexes
            migrationBuilder.CreateIndex(
                name: "SVCC_Pre_PorEmpleadorCUIT",
                table: "SVCC_Presentacion",
                column: "EmpleadorCUIT");

            migrationBuilder.CreateIndex(
                name: "SVCC_Pre_PorIdMotivo",
                table: "SVCC_Presentacion",
                column: "IdMotivo");

            migrationBuilder.CreateIndex(
                name: "SVCC_Pre_PorPresentacionFecha",
                table: "SVCC_Presentacion",
                column: "PresentacionFecha");
        }
    }
}
