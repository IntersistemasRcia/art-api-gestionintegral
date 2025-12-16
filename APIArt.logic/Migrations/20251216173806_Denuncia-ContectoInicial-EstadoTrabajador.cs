using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaContectoInicialEstadoTrabajador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DenunciaContactoInicial",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InternoDenuncia = table.Column<int>(type: "int", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApellidoNombres = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RelacionConFamiliar = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TipoDenuncia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TipoSiniestro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_DenunciaContactoInicial", x => x.Interno);
                    table.ForeignKey(
                        name: "FK_DenunciaContactoInicial_Denuncia_InternoDenuncia",
                        column: x => x.InternoDenuncia,
                        principalTable: "Denuncia",
                        principalColumn: "Interno",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DenunciaEstadoTrabajador",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InternoDenuncia = table.Column<int>(type: "int", nullable: false),
                    EstaConsciente = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Habla = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Gravedad = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Respira = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TieneHemorragia = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    ContextoDenuncia = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_DenunciaEstadoTrabajador", x => x.Interno);
                    table.ForeignKey(
                        name: "FK_DenunciaEstadoTrabajador_Denuncia_InternoDenuncia",
                        column: x => x.InternoDenuncia,
                        principalTable: "Denuncia",
                        principalColumn: "Interno",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaContactoInicial_InternoDenuncia",
                table: "DenunciaContactoInicial",
                column: "InternoDenuncia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaEstadoTrabajador_InternoDenuncia",
                table: "DenunciaEstadoTrabajador",
                column: "InternoDenuncia",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DenunciaContactoInicial");

            migrationBuilder.DropTable(
                name: "DenunciaEstadoTrabajador");
        }
    }
}
