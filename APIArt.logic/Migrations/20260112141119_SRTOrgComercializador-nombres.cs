using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTOrgComercializadornombres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadorComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropForeignKey(
                name: "FK_SRTOrganizadorComercializador_SRTGrupoOrganizador_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadorComercializador");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SRTOrganizadorComercializador",
                table: "SRTOrganizadorComercializador");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SRTGrupoOrganizador",
                table: "SRTGrupoOrganizador");

            migrationBuilder.RenameTable(
                name: "SRTOrganizadorComercializador",
                newName: "SRTOrganizadoresComercializadores");

            migrationBuilder.RenameTable(
                name: "SRTGrupoOrganizador",
                newName: "SRTGruposOrganizadores");

            migrationBuilder.RenameIndex(
                name: "IX_SRTOrganizadorComercializador_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadoresComercializadores",
                newName: "IX_SRTOrganizadoresComercializadores_SRTGrupoOrganizadorInterno");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SRTOrganizadoresComercializadores",
                table: "SRTOrganizadoresComercializadores",
                column: "Interno");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SRTGruposOrganizadores",
                table: "SRTGruposOrganizadores",
                column: "Interno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadoresComercializadores_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                column: "SRTOrganizadorComercializadorInterno",
                principalTable: "SRTOrganizadoresComercializadores",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SRTOrganizadoresComercializadores_SRTGruposOrganizadores_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadoresComercializadores",
                column: "SRTGrupoOrganizadorInterno",
                principalTable: "SRTGruposOrganizadores",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadoresComercializadores_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropForeignKey(
                name: "FK_SRTOrganizadoresComercializadores_SRTGruposOrganizadores_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadoresComercializadores");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SRTOrganizadoresComercializadores",
                table: "SRTOrganizadoresComercializadores");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SRTGruposOrganizadores",
                table: "SRTGruposOrganizadores");

            migrationBuilder.RenameTable(
                name: "SRTOrganizadoresComercializadores",
                newName: "SRTOrganizadorComercializador");

            migrationBuilder.RenameTable(
                name: "SRTGruposOrganizadores",
                newName: "SRTGrupoOrganizador");

            migrationBuilder.RenameIndex(
                name: "IX_SRTOrganizadoresComercializadores_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadorComercializador",
                newName: "IX_SRTOrganizadorComercializador_SRTGrupoOrganizadorInterno");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SRTOrganizadorComercializador",
                table: "SRTOrganizadorComercializador",
                column: "Interno");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SRTGrupoOrganizador",
                table: "SRTGrupoOrganizador",
                column: "Interno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadorComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                column: "SRTOrganizadorComercializadorInterno",
                principalTable: "SRTOrganizadorComercializador",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SRTOrganizadorComercializador_SRTGrupoOrganizador_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadorComercializador",
                column: "SRTGrupoOrganizadorInterno",
                principalTable: "SRTGrupoOrganizador",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
