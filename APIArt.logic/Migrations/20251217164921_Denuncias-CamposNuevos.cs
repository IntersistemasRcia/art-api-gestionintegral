using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciasCamposNuevos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PrestadorTraslado",
                table: "DenunciaEstadoTrabajador",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificaContactoInicial",
                table: "DenunciaEstadoTrabajador",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CodLocalidad",
                table: "DenunciaContactoInicial",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CodPostal",
                table: "DenunciaContactoInicial",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Localidad",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrestadorTraslado",
                table: "DenunciaEstadoTrabajador");

            migrationBuilder.DropColumn(
                name: "VerificaContactoInicial",
                table: "DenunciaEstadoTrabajador");

            migrationBuilder.DropColumn(
                name: "CodLocalidad",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "CodPostal",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "Localidad",
                table: "DenunciaContactoInicial");
        }
    }
}
