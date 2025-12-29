using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciasArreglos3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM DenunciaSiniestro WHERE Denuncia NOT IN (SELECT DenunciaNro FROM Denuncia)");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_DenunciaSiniestro_Denuncia_Denuncia",
            //    table: "DenunciaSiniestro");

            migrationBuilder.AddForeignKey(
                name: "FK_DenunciaSiniestro_Denuncia_Denuncia",
                table: "DenunciaSiniestro",
                column: "Denuncia",
                principalTable: "Denuncia",
                principalColumn: "DenunciaNro",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DenunciaSiniestro_Denuncia_Denuncia",
                table: "DenunciaSiniestro");

            migrationBuilder.AddForeignKey(
                name: "FK_DenunciaSiniestro_Denuncia_Denuncia",
                table: "DenunciaSiniestro",
                column: "Denuncia",
                principalTable: "Denuncia",
                principalColumn: "Interno");
        }
    }
}
