using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SRTComercializadorAsociadosAjuste : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializadorAsociados_SRTComercializador_ComercializadorInterno",
                table: "SRTComercializadorAsociados");

            migrationBuilder.RenameColumn(
                name: "ComercializadorInterno",
                table: "SRTComercializadorAsociados",
                newName: "SRTComercializadorInterno1");

            migrationBuilder.RenameIndex(
                name: "IX_SRTComercializadorAsociados_ComercializadorInterno",
                table: "SRTComercializadorAsociados",
                newName: "IX_SRTComercializadorAsociados_SRTComercializadorInterno1");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializadorAsociados_SRTComercializador_SRTComercializadorInterno1",
                table: "SRTComercializadorAsociados",
                column: "SRTComercializadorInterno1",
                principalTable: "SRTComercializador",
                principalColumn: "SRTComercializadorInterno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializadorAsociados_SRTComercializador_SRTComercializadorInterno1",
                table: "SRTComercializadorAsociados");

            migrationBuilder.RenameColumn(
                name: "SRTComercializadorInterno1",
                table: "SRTComercializadorAsociados",
                newName: "ComercializadorInterno");

            migrationBuilder.RenameIndex(
                name: "IX_SRTComercializadorAsociados_SRTComercializadorInterno1",
                table: "SRTComercializadorAsociados",
                newName: "IX_SRTComercializadorAsociados_ComercializadorInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializadorAsociados_SRTComercializador_ComercializadorInterno",
                table: "SRTComercializadorAsociados",
                column: "ComercializadorInterno",
                principalTable: "SRTComercializador",
                principalColumn: "SRTComercializadorInterno");
        }
    }
}
