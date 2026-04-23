using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SRTPolizasSRTComercializadorAsociados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_SRTComercializadoresOrganizadores_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropIndex(
                name: "IX_SRTComercializador_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador");

            migrationBuilder.AddColumn<int>(
                name: "SRTComercializadorAsociadoInterno",
                table: "SRTPoliza",
                type: "int",
                nullable: true);
            
            migrationBuilder.CreateTable(
                name: "SRTComercializadorAsociados",
                columns: table => new
                {
                    SRTComercializadorAsociadoInterno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SRTComercializadorInterno = table.Column<int>(type: "int", nullable: false),
                    ComercializadorInterno = table.Column<int>(type: "int", nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AsociadoId = table.Column<int>(type: "int", nullable: false),
                    FechaBaja = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_SRTComercializadorAsociados", x => x.SRTComercializadorAsociadoInterno);
                    table.ForeignKey(
                        name: "FK_SRTComercializadorAsociados_SRTComercializador_ComercializadorInterno",
                        column: x => x.ComercializadorInterno,
                        principalTable: "SRTComercializador",
                        principalColumn: "SRTComercializadorInterno");
                    table.ForeignKey(
                        name: "FK_SRTComercializadorAsociados_SRTComercializador_SRTComercializadorInterno",
                        column: x => x.SRTComercializadorInterno,
                        principalTable: "SRTComercializador",
                        principalColumn: "SRTComercializadorInterno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SRTPolizasHistorial",
                columns: table => new
                {
                    SRTPolizaHistorialInterno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CUIT = table.Column<double>(type: "float", nullable: true),
                    Numero = table.Column<int>(type: "int", nullable: true),
                    NumeroSolicitud = table.Column<int>(type: "int", nullable: true),
                    CodigoOperacion = table.Column<int>(type: "int", nullable: true),
                    CodigoMotivoSorteo = table.Column<int>(type: "int", nullable: true),
                    ReferenciaART = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    CIIU = table.Column<int>(type: "int", nullable: true),
                    CuotaResultante = table.Column<double>(type: "float", nullable: true),
                    CantTrabajadores = table.Column<int>(type: "int", nullable: true),
                    MasaSalarial = table.Column<double>(type: "float", nullable: true),
                    Bonificacion = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    ClausulaPenal = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    UnicoEstablecimiento = table.Column<byte>(type: "tinyint", nullable: true),
                    EsPrestadorMedico = table.Column<byte>(type: "tinyint", nullable: true),
                    RefEmpleadorInterno = table.Column<int>(type: "int", nullable: true),
                    SRTComercializadorInterno = table.Column<int>(type: "int", nullable: true),
                    FirmanteEmpleadorInterno = table.Column<int>(type: "int", nullable: true),
                    FirmanteARTInterno = table.Column<int>(type: "int", nullable: true),
                    Empleador_Denominacion = table.Column<string>(type: "varchar(127)", unicode: false, maxLength: 127, nullable: true),
                    Empleador_Email = table.Column<string>(type: "varchar(63)", unicode: false, maxLength: 63, nullable: true),
                    Empleador_Telefono = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    Empleador_Movil = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    Empleador_Domicilio_Calle = table.Column<string>(type: "varchar(127)", unicode: false, maxLength: 127, nullable: true),
                    Empleador_Domicilio_Altura = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    Empleador_Domicilio_Piso = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    Empleador_Domicilio_Depto = table.Column<string>(type: "varchar(31)", unicode: false, maxLength: 31, nullable: true),
                    Empleador_Domicilio_CP = table.Column<short>(type: "smallint", nullable: true),
                    Empleador_Domicilio_Localidad_Codigo = table.Column<int>(type: "int", nullable: true),
                    Empleador_Domicilio_Localidad_Descripcion = table.Column<string>(type: "varchar(127)", unicode: false, maxLength: 127, nullable: true),
                    Empleador_Domicilio_Provincia_Codigo = table.Column<int>(type: "int", nullable: true),
                    Empleador_Domicilio_Provincia_Descripcion = table.Column<string>(type: "varchar(127)", unicode: false, maxLength: 127, nullable: true),
                    Estado_Codigo = table.Column<int>(type: "int", nullable: true),
                    Estado_Fecha = table.Column<DateTime>(type: "datetime", nullable: true),
                    Alicuota_PagoILT = table.Column<byte>(type: "tinyint", nullable: true),
                    Alicuota_SumaFija = table.Column<double>(type: "float", nullable: true),
                    Alicuota_CuotaVariable = table.Column<double>(type: "float", nullable: true),
                    Alicuota_Nivel = table.Column<byte>(type: "tinyint", nullable: true),
                    Alicuota_FFE = table.Column<double>(type: "float", nullable: true),
                    Vigencia_Desde = table.Column<DateOnly>(type: "date", nullable: true),
                    Vigencia_Hasta = table.Column<DateOnly>(type: "date", nullable: true),
                    Movimiento_CodigoOperacion = table.Column<int>(type: "int", nullable: true),
                    Movimiento_Fecha = table.Column<DateTime>(type: "datetime", nullable: true),
                    Movimiento_PdmId = table.Column<int>(type: "int", nullable: true),
                    Archivo = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    SRTComercializadorAsociadoInterno = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SRTPolizasHistorial", x => x.SRTPolizaHistorialInterno);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SRTPoliza_SRTComercializadorAsociadoInterno",
                table: "SRTPoliza",
                column: "SRTComercializadorAsociadoInterno");

            migrationBuilder.CreateIndex(
                name: "IX_SRTComercializadorAsociados_ComercializadorInterno",
                table: "SRTComercializadorAsociados",
                column: "ComercializadorInterno");

            migrationBuilder.CreateIndex(
                name: "IX_SRTComercializadorAsociados_SRTComercializadorInterno",
                table: "SRTComercializadorAsociados",
                column: "SRTComercializadorInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTPoliza_SRTComercializadorAsociados_SRTComercializadorAsociadoInterno",
                table: "SRTPoliza",
                column: "SRTComercializadorAsociadoInterno",
                principalTable: "SRTComercializadorAsociados",
                principalColumn: "SRTComercializadorAsociadoInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTPoliza_SRTFirmantePoliza_FirmanteARTInterno",
                table: "SRTPoliza",
                column: "FirmanteARTInterno",
                principalTable: "SRTFirmantePoliza",
                principalColumn: "SRTFirmantePolizaInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTPoliza_SRTFirmantePoliza_FirmanteEmpleadorInterno",
                table: "SRTPoliza",
                column: "FirmanteEmpleadorInterno",
                principalTable: "SRTFirmantePoliza",
                principalColumn: "SRTFirmantePolizaInterno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTPoliza_SRTComercializadorAsociados_SRTComercializadorAsociadoInterno",
                table: "SRTPoliza");

            migrationBuilder.DropForeignKey(
                name: "FK_SRTPoliza_SRTFirmantePoliza_FirmanteARTInterno",
                table: "SRTPoliza");

            migrationBuilder.DropForeignKey(
                name: "FK_SRTPoliza_SRTFirmantePoliza_FirmanteEmpleadorInterno",
                table: "SRTPoliza");

            migrationBuilder.DropTable(
                name: "SRTComercializadorAsociados");

            migrationBuilder.DropTable(
                name: "SRTPolizasHistorial");

            migrationBuilder.DropIndex(
                name: "IX_SRTPoliza_SRTComercializadorAsociadoInterno",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "SRTComercializadorAsociadoInterno",
                table: "SRTPoliza");

            migrationBuilder.AddColumn<int>(
                name: "SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SRTComercializador_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador",
                column: "SRTComercializadorOrganizadorInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_SRTComercializadoresOrganizadores_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador",
                column: "SRTComercializadorOrganizadorInterno",
                principalTable: "SRTComercializadoresOrganizadores",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
