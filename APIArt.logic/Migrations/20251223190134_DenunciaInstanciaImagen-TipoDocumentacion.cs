using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaInstanciaImagenTipoDocumentacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TipoDocumentacion",
                table: "DenunciaInstanciaImagenes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoDocumentacion",
                table: "DenunciaInstanciaImagenes");
        }
    }
}
