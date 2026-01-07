using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciasArreglos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DenunciaInstanciaImagenes_DenunciaInstancia_DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes");

            //migrationBuilder.DropIndex(
            //    name: "IX_DenunciaInstanciaImagenes_DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes");

            //migrationBuilder.DropColumn(
            //    name: "DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes");
            migrationBuilder.Sql(@"DELETE FROM DenunciaInstanciaImagenes WHERE InternoDenInst NOT IN (SELECT Interno FROM DenunciaInstancia)");

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaInstanciaImagenes_InternoDenInst",
                table: "DenunciaInstanciaImagenes",
                column: "InternoDenInst");

            migrationBuilder.AddForeignKey(
                name: "FK_DenunciaInstanciaImagenes_DenunciaInstancia_InternoDenInst",
                table: "DenunciaInstanciaImagenes",
                column: "InternoDenInst",
                principalTable: "DenunciaInstancia",
                principalColumn: "Interno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DenunciaInstanciaImagenes_DenunciaInstancia_InternoDenInst",
                table: "DenunciaInstanciaImagenes");

            migrationBuilder.DropIndex(
                name: "IX_DenunciaInstanciaImagenes_InternoDenInst",
                table: "DenunciaInstanciaImagenes");

            migrationBuilder.AddColumn<int>(
                name: "DenunciaInstanciaInterno",
                table: "DenunciaInstanciaImagenes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaInstanciaImagenes_DenunciaInstanciaInterno",
                table: "DenunciaInstanciaImagenes",
                column: "DenunciaInstanciaInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_DenunciaInstanciaImagenes_DenunciaInstancia_DenunciaInstanciaInterno",
                table: "DenunciaInstanciaImagenes",
                column: "DenunciaInstanciaInterno",
                principalTable: "DenunciaInstancia",
                principalColumn: "Interno");
        }
    }
}
