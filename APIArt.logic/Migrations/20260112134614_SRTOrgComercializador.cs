using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTOrgComercializador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "SRTGrupoOrganizador",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SRTGrupoOrganizador", x => x.Interno);
                });
            migrationBuilder.Sql(@"INSERT INTO SRTGrupoOrganizador (Descripcion, CreatedAt) VALUES ('Sin Grupo', GETDATE())");

            migrationBuilder.CreateTable(
                name: "SRTOrganizadorComercializador",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SRTGrupoOrganizadorInterno = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SRTOrganizadorComercializador", x => x.Interno);
                    table.ForeignKey(
                        name: "FK_SRTOrganizadorComercializador_SRTGrupoOrganizador_SRTGrupoOrganizadorInterno",
                        column: x => x.SRTGrupoOrganizadorInterno,
                        principalTable: "SRTGrupoOrganizador",
                        principalColumn: "Interno",
                        onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.Sql(@"INSERT INTO SRTOrganizadorComercializador (SRTGrupoOrganizadorInterno, Observaciones, CreatedAt) VALUES (1, 'No Asignado', GETDATE())");

            migrationBuilder.CreateIndex(
                name: "IX_SRTComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                column: "SRTOrganizadorComercializadorInterno");

            migrationBuilder.CreateIndex(
                name: "IX_SRTOrganizadorComercializador_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadorComercializador",
                column: "SRTGrupoOrganizadorInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadorComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                column: "SRTOrganizadorComercializadorInterno",
                principalTable: "SRTOrganizadorComercializador",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadorComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropTable(
                name: "SRTOrganizadorComercializador");

            migrationBuilder.DropTable(
                name: "SRTGrupoOrganizador");

            migrationBuilder.DropIndex(
                name: "IX_SRTComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador");
        }
    }
}
