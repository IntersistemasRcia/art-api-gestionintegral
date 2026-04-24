using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaSiniestroCambios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaAnulacion",
                table: "DenunciaSiniestro",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoAnulacion",
                table: "DenunciaSiniestro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioAnulacion",
                table: "DenunciaSiniestro",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaAnulacion",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "MotivoAnulacion",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "UsuarioAnulacion",
                table: "DenunciaSiniestro");
        }
    }
}
