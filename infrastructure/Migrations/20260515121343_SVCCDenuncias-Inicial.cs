using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SVCCDenunciasInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "SRTComunicacionesLog",
            //    columns: table => new
            //    {
            //        Interno = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SvccPreInterno = table.Column<int>(type: "int", nullable: false),
            //        IdPresentacion = table.Column<int>(type: "int", nullable: true),
            //        Cuit = table.Column<double>(type: "float", nullable: false),
            //        TipoProceso = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
            //        Fecha = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        Usuario = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
            //        PayloadEnviado = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
            //        PayloadRespuesta = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
            //        ResultadoTecnico = table.Column<string>(type: "varchar(254)", unicode: false, maxLength: 254, nullable: true),
            //        EstadoFuncional = table.Column<string>(type: "varchar(254)", unicode: false, maxLength: 254, nullable: true),
            //        Observaciones = table.Column<string>(type: "varchar(254)", unicode: false, maxLength: 254, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("SRT_Log_PorInterno", x => x.Interno);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "SVCCDenuncia",
            //    columns: table => new
            //    {
            //        Interno = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Cuit = table.Column<decimal>(type: "decimal(11,0)", precision: 11, scale: 0, nullable: true),
            //        CodigoEstablecimientoEmpresa = table.Column<int>(type: "int", nullable: true),
            //        CodigoDenuncia = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
            //        CodigoVisita = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
            //        FechaDenuncia = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        Estado = table.Column<int>(type: "int", nullable: true),
            //        EstadoFecha = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        MotivoBaja = table.Column<int>(type: "int", nullable: true),
            //        TipoOrganismo = table.Column<int>(type: "int", nullable: true),
            //        Organismo = table.Column<int>(type: "int", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("SVCCDen_PorInterno", x => x.Interno);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "SVCCDenunciaDetalle",
            //    columns: table => new
            //    {
            //        Interno = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SvccDenunciaInterno = table.Column<int>(type: "int", nullable: true),
            //        CodigoDetalle = table.Column<int>(type: "int", nullable: true),
            //        FechaNotificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        FechaRegularizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        FechaPlazoRegularizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CodigoResultado = table.Column<int>(type: "int", nullable: true),
            //        CodigoMotivo = table.Column<int>(type: "int", nullable: true),
            //        Observacion = table.Column<string>(type: "varchar(1000)", unicode: false, maxLength: 1000, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("SVCCDenDet_PorInterno", x => x.Interno);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "SVCCDenunciasLog",
            //    columns: table => new
            //    {
            //        Interno = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SvccDenInterno = table.Column<int>(type: "int", nullable: false),
            //        Cuit = table.Column<double>(type: "float", nullable: false),
            //        TipoProceso = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
            //        Fecha = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        Usuario = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
            //        PayloadEnviado = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
            //        PayloadRespuesta = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
            //        ResultadoTecnico = table.Column<string>(type: "varchar(254)", unicode: false, maxLength: 254, nullable: true),
            //        EstadoFuncional = table.Column<string>(type: "varchar(254)", unicode: false, maxLength: 254, nullable: true),
            //        Observaciones = table.Column<string>(type: "varchar(254)", unicode: false, maxLength: 254, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("SVCCDen_Log_PorInterno", x => x.Interno);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "SRT_Log_PorCUIT",
            //    table: "SRTComunicacionesLog",
            //    columns: new[] { "Cuit", "Interno" },
            //    descending: new[] { false, true });

            //migrationBuilder.CreateIndex(
            //    name: "SRT_Log_PorIdPresentacion",
            //    table: "SRTComunicacionesLog",
            //    columns: new[] { "IdPresentacion", "Interno" },
            //    descending: new[] { false, true });

            //migrationBuilder.CreateIndex(
            //    name: "SRT_Log_PorSVCC_Pre_Interno",
            //    table: "SRTComunicacionesLog",
            //    columns: new[] { "SvccPreInterno", "Interno" },
            //    descending: new[] { false, true });

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_PorCodigoDenuncia",
            //    table: "SVCCDenuncia",
            //    column: "CodigoDenuncia");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_PorCodigoEstablecimientoEmpresa",
            //    table: "SVCCDenuncia",
            //    column: "CodigoEstablecimientoEmpresa");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_PorCodigoVisita",
            //    table: "SVCCDenuncia",
            //    column: "CodigoVisita");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_PorCuit",
            //    table: "SVCCDenuncia",
            //    column: "Cuit");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_PorEstado",
            //    table: "SVCCDenuncia",
            //    column: "Estado");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_PorMotivoBaja",
            //    table: "SVCCDenuncia",
            //    column: "MotivoBaja");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDenDet_PorCodigoDetalle",
            //    table: "SVCCDenunciaDetalle",
            //    column: "CodigoDetalle");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDenDet_PorCodigoMotivo",
            //    table: "SVCCDenunciaDetalle",
            //    column: "CodigoMotivo");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDenDet_PorCodigoResultado",
            //    table: "SVCCDenunciaDetalle",
            //    column: "CodigoResultado");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDenDet_PorSVCCDenunciaInterno",
            //    table: "SVCCDenunciaDetalle",
            //    column: "SvccDenunciaInterno");

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_Log_PorCUIT",
            //    table: "SVCCDenunciasLog",
            //    columns: new[] { "Cuit", "Interno" },
            //    descending: new[] { false, true });

            //migrationBuilder.CreateIndex(
            //    name: "SVCCDen_Log_PorSVCCDen_Interno",
            //    table: "SVCCDenunciasLog",
            //    columns: new[] { "SvccDenInterno", "Interno" },
            //    descending: new[] { false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "SRTComunicacionesLog");

            //migrationBuilder.DropTable(
            //    name: "SVCCDenuncia");

            //migrationBuilder.DropTable(
            //    name: "SVCCDenunciaDetalle");

            //migrationBuilder.DropTable(
            //    name: "SVCCDenunciasLog");
        }
    }
}
