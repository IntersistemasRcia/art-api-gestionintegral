using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaContactoInicialDireccion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DomicilioCalle",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DomicilioDepartamento",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DomicilioEntreCalle",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DomicilioNumero",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DomicilioPiso",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DomicilioYCalle",
                table: "DenunciaContactoInicial",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DomicilioCalle",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "DomicilioDepartamento",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "DomicilioEntreCalle",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "DomicilioNumero",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "DomicilioPiso",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "DomicilioYCalle",
                table: "DenunciaContactoInicial");
        }
    }
}
