using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTComeRefDatorel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_ReferenteDatos_ReferenteDatosInterno",
                table: "SRTComercializador",
                column: "ReferenteDatosInterno",
                principalTable: "ReferenteDatos",
                principalColumn: "Interno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_ReferenteDatos_ReferenteDatosInterno",
                table: "SRTComercializador");
        }
    }
}
