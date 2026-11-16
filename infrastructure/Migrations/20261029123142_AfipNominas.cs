using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class AfipNominas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AFIPArchivoDeterminativas",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AfipArchivoInterno = table.Column<int>(type: "int", nullable: true),
                    Registro = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("AFIPArcDet_PorInterno", x => x.Interno);
                });

            migrationBuilder.CreateTable(
                name: "AFIPArchivoNominas",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AfipArchivoInterno = table.Column<int>(type: "int", nullable: true),
                    Registro = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("AFIPArcNom_PorInterno", x => x.Interno);
                });

            migrationBuilder.CreateTable(
                name: "AFIPArchivoTransferencias",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AfipArchivoInterno = table.Column<int>(type: "int", nullable: true),
                    Registro = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("AFIPArcTra_PorInterno", x => x.Interno);
                });

            migrationBuilder.CreateTable(
                name: "AFIPNominas",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AfipArchivoInterno = table.Column<int>(type: "int", nullable: true),
                    AFIPArchivoNominasInterno = table.Column<int>(type: "int", nullable: true),
                    CuitContribuyente = table.Column<decimal>(type: "decimal(11,0)", nullable: true),
                    Periodo = table.Column<int>(type: "int", nullable: true),
                    ObligacionNumero = table.Column<decimal>(type: "decimal(12,0)", nullable: true),
                    ObligacionSecuencia = table.Column<short>(type: "smallint", nullable: true),
                    Banco = table.Column<short>(type: "smallint", nullable: true),
                    CodigoRectificativa = table.Column<bool>(type: "bit", nullable: true),
                    FechaPresentacion = table.Column<DateTime>(type: "date", nullable: true),
                    CuitAportante = table.Column<decimal>(type: "decimal(11,0)", nullable: true),
                    ModalidadContratacion = table.Column<short>(type: "smallint", nullable: true),
                    ZonaGeografica = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true),
                    Actividad = table.Column<short>(type: "smallint", nullable: true),
                    PorcentajeReduccion = table.Column<decimal>(type: "decimal(4,2)", nullable: true),
                    RemuneracionTotal = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    RemuneracionImponible = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    PorcentajeAdicionalTareaRiesgosa = table.Column<decimal>(type: "decimal(4,2)", nullable: true),
                    AporteObligatorioSS = table.Column<decimal>(type: "decimal(11,2)", nullable: true),
                    AporteVoluntarioSS = table.Column<decimal>(type: "decimal(11,2)", nullable: true),
                    CodigoART = table.Column<int>(type: "int", nullable: true),
                    FechaProceso = table.Column<DateTime>(type: "date", nullable: true),
                    CondicionCuil = table.Column<byte>(type: "tinyint", nullable: true),
                    BaseImponibleAportes = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    VersionAplicativo = table.Column<byte>(type: "tinyint", nullable: true),
                    CodigoSiniestrado = table.Column<byte>(type: "tinyint", nullable: true),
                    SituacionCuil = table.Column<byte>(type: "tinyint", nullable: true),
                    Situacion1 = table.Column<byte>(type: "tinyint", nullable: true),
                    Situacion1DiaDesde = table.Column<byte>(type: "tinyint", nullable: true),
                    Situacion2 = table.Column<byte>(type: "tinyint", nullable: true),
                    Situacion2DiaDesde = table.Column<byte>(type: "tinyint", nullable: true),
                    Situacion3 = table.Column<byte>(type: "tinyint", nullable: true),
                    Situacion3DiaDesde = table.Column<byte>(type: "tinyint", nullable: true),
                    Sueldo = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    SueldoAnualComplementario = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    ImporteHorasExtras = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    ImporteZonaDesfavorable = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    ImporteVacaciones = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    CantidadDiasTrabajados = table.Column<byte>(type: "tinyint", nullable: true),
                    ReleaseVersion = table.Column<byte>(type: "tinyint", nullable: true),
                    Adicionales = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    Premios = table.Column<decimal>(type: "decimal(14,2)", nullable: true),
                    ConceptosNoRemunerativos = table.Column<decimal>(type: "decimal(14,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("AFIPNom_PorInterno", x => x.Interno);
                });

            migrationBuilder.CreateIndex(
                name: "AFIPArcDet_PorAfipArchivoInterno",
                table: "AFIPArchivoDeterminativas",
                column: "AfipArchivoInterno");

            migrationBuilder.CreateIndex(
                name: "AFIPArcNom_PorAfipArchivoInterno",
                table: "AFIPArchivoNominas",
                column: "AfipArchivoInterno");

            migrationBuilder.CreateIndex(
                name: "AFIPArcTra_PorAfipArchivoInterno",
                table: "AFIPArchivoTransferencias",
                column: "AfipArchivoInterno");

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorAfipArchivoInterno",
                table: "AFIPNominas",
                column: "AfipArchivoInterno");

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorAFIPArchivoNominasInterno",
                table: "AFIPNominas",
                column: "AFIPArchivoNominasInterno");

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorCuitAportante",
                table: "AFIPNominas",
                columns: new[] { "CuitAportante", "Periodo", "CuitContribuyente" });

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorCuitContribuyente",
                table: "AFIPNominas",
                columns: new[] { "CuitContribuyente", "Periodo", "CuitAportante" });

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorObligacionNumero",
                table: "AFIPNominas",
                columns: new[] { "ObligacionNumero", "ObligacionSecuencia" });

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorObligacionSecuencia",
                table: "AFIPNominas",
                columns: new[] { "ObligacionSecuencia", "ObligacionNumero" });

            migrationBuilder.CreateIndex(
                name: "AFIPNom_PorPeriodo",
                table: "AFIPNominas",
                columns: new[] { "Periodo", "CuitContribuyente", "CuitAportante" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AFIPArchivoDeterminativas");

            migrationBuilder.DropTable(
                name: "AFIPArchivoNominas");

            migrationBuilder.DropTable(
                name: "AFIPArchivoTransferencias");

            migrationBuilder.DropTable(
                name: "AFIPNominas");
        }
    }
}
