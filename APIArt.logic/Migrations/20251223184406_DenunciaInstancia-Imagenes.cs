using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaInstanciaImagenes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes",
            //    type: "int",
            //    nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Denuncia",
                table: "DenunciaInstancia",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "DenunciaInterno",
            //    table: "DenunciaInstancia",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_DenunciaInstanciaImagenes_DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes",
            //    column: "DenunciaInstanciaInterno");

            //migrationBuilder.CreateIndex(
            //    name: "IX_DenunciaInstancia_DenunciaInterno",
            //    table: "DenunciaInstancia",
            //    column: "DenunciaInterno");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DenunciaInstancia_Denuncia_DenunciaInterno",
            //    table: "DenunciaInstancia",
            //    column: "DenunciaInterno",
            //    principalTable: "Denuncia",
            //    principalColumn: "Interno");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DenunciaInstanciaImagenes_DenunciaInstancia_DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes",
            //    column: "DenunciaInstanciaInterno",
            //    principalTable: "DenunciaInstancia",
            //    principalColumn: "Interno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DenunciaInstancia_Denuncia_DenunciaInterno",
            //    table: "DenunciaInstancia");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DenunciaInstanciaImagenes_DenunciaInstancia_DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes");

            //migrationBuilder.DropIndex(
            //    name: "IX_DenunciaInstanciaImagenes_DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes");

            //migrationBuilder.DropIndex(
            //    name: "IX_DenunciaInstancia_DenunciaInterno",
            //    table: "DenunciaInstancia");

            //migrationBuilder.DropColumn(
            //    name: "DenunciaInstanciaInterno",
            //    table: "DenunciaInstanciaImagenes");

            //migrationBuilder.DropColumn(
            //    name: "DenunciaInterno",
            //    table: "DenunciaInstancia");

            migrationBuilder.AlterColumn<double>(
                name: "Denuncia",
                table: "DenunciaInstancia",
                type: "float",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
