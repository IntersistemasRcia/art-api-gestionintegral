using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciasArreglos2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DenunciaInstancia_Denuncia_DenunciaInterno",
            //    table: "DenunciaInstancia");

            //migrationBuilder.DropIndex(
            //    name: "IX_DenunciaInstancia_DenunciaInterno",
            //    table: "DenunciaInstancia");

            //migrationBuilder.DropColumn(
            //    name: "DenunciaInterno",
            //    table: "DenunciaInstancia");

            migrationBuilder.AlterColumn<int>(
                name: "DenunciaNro",
                table: "Denuncia",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Denuncia_DenunciaNro",
                table: "Denuncia",
                column: "DenunciaNro");

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaInstancia_Denuncia",
                table: "DenunciaInstancia",
                column: "Denuncia");

            migrationBuilder.AddForeignKey(
                name: "FK_DenunciaInstancia_Denuncia_Denuncia",
                table: "DenunciaInstancia",
                column: "Denuncia",
                principalTable: "Denuncia",
                principalColumn: "DenunciaNro",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DenunciaInstancia_Denuncia_Denuncia",
                table: "DenunciaInstancia");

            migrationBuilder.DropIndex(
                name: "IX_DenunciaInstancia_Denuncia",
                table: "DenunciaInstancia");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Denuncia_DenunciaNro",
                table: "Denuncia");

            migrationBuilder.AddColumn<int>(
                name: "DenunciaInterno",
                table: "DenunciaInstancia",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DenunciaNro",
                table: "Denuncia",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaInstancia_DenunciaInterno",
                table: "DenunciaInstancia",
                column: "DenunciaInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_DenunciaInstancia_Denuncia_DenunciaInterno",
                table: "DenunciaInstancia",
                column: "DenunciaInterno",
                principalTable: "Denuncia",
                principalColumn: "Interno");
        }
    }
}
