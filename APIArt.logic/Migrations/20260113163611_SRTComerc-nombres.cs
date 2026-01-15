using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTComercnombres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadoresComercializadores_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropTable(
                name: "SRTOrganizadoresComercializadores");

            migrationBuilder.DropTable(
                name: "SRTGruposOrganizadores");

            migrationBuilder.RenameColumn(
                name: "SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                newName: "SRTComercializadorOrganizadorInterno");

            migrationBuilder.RenameIndex(
                name: "IX_SRTComercializador_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                newName: "IX_SRTComercializador_SRTComercializadorOrganizadorInterno");

            migrationBuilder.CreateTable(
                name: "SRTComercializadoresGOrganizadores",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CUIL = table.Column<long>(type: "bigint", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenteDatosInterno = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SRTComercializadoresGOrganizadores", x => x.Interno);
                });

            migrationBuilder.CreateTable(
                name: "SRTComercializadoresOrganizadores",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SRTComercializadorGOrganizadorInterno = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CUIL = table.Column<long>(type: "bigint", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenteDatosInterno = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SRTComercializadoresOrganizadores", x => x.Interno);
                    table.ForeignKey(
                        name: "FK_SRTComercializadoresOrganizadores_SRTComercializadoresGOrganizadores_SRTComercializadorGOrganizadorInterno",
                        column: x => x.SRTComercializadorGOrganizadorInterno,
                        principalTable: "SRTComercializadoresGOrganizadores",
                        principalColumn: "Interno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"SET IDENTITY_INSERT SRTComercializadoresGOrganizadores ON; INSERT INTO SRTComercializadoresGOrganizadores (Interno, Descripcion, CreatedAt, CUIL, ReferenteDatosInterno) VALUES (0, 'Sin Grupo', GETDATE(), 0, 0); SET IDENTITY_INSERT SRTComercializadoresGOrganizadores OFF;");
            migrationBuilder.Sql(@"SET IDENTITY_INSERT SRTComercializadoresOrganizadores ON; INSERT INTO SRTComercializadoresOrganizadores (Interno, SRTComercializadorGOrganizadorInterno, Observaciones, CreatedAt, CUIL, ReferenteDatosInterno) VALUES (0, 0, 'Sin Grupo', GETDATE(), 0, 0); SET IDENTITY_INSERT SRTComercializadoresOrganizadores OFF;");
            migrationBuilder.Sql(@"UPDATE SRTComercializador SET SRTComercializadorOrganizadorInterno = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SRTComercializadoresOrganizadores_SRTComercializadorGOrganizadorInterno",
                table: "SRTComercializadoresOrganizadores",
                column: "SRTComercializadorGOrganizadorInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_SRTComercializadoresOrganizadores_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador",
                column: "SRTComercializadorOrganizadorInterno",
                principalTable: "SRTComercializadoresOrganizadores",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql(@"ALTER   VIEW [dbo].[vComercializador] AS
                SELECT Comercializador.*
	                ,Referente.TipoDocumento Referente_TipoDocumento
	                ,Referente.NroDocumento Referente_NroDocumento
	                ,Referente.RazonSocial Referente_RazonSocial
	                ,Referente.EstadoClave Referente_EstadoClave
	                ,Referente.FechaNacimiento Referente_FechaNacimiento
	                ,Referente.DomicilioCalle Referente_DomicilioCalle
	                ,Referente.DomicilioNro Referente_DomicilioNro
	                ,Referente.DomicilioPiso Referente_DomicilioPiso
	                ,Referente.DomicilioDpto Referente_DomicilioDpto
	                ,Referente.DomicilioEntreCalle1 Referente_DomicilioEntreCalle1
	                ,Referente.DomicilioEntreCalle2 Referente_DomicilioEntreCalle2
	                ,Referente.CodLocalidadSRT Referente_CodLocalidadSRT
	                ,Referente.CodLocalidadPostal Referente_CodLocalidadPostal
	                ,Referente.Telefonos Referente_Telefonos
	                ,Referente.email Referente_email
	                ,Referente.ActividadPrincipal Referente_ActividadPrincipal
	                ,Referente.IdActividadPrincipal Referente_IdActividadPrincipal
	                ,Referente.IdPersona Referente_IdPersona
	                ,Referente.TipoPersona Referente_TipoPersona
	                ,Referente.TipoClave Referente_TipoClave
	                ,Referente.SRTLocalidadInterno Referente_SRTLocalidadInterno
	                ,ComercializadorOrganizador.Interno AS ComercializadorOrganizadorInterno
	                ,ComercializadorOrganizador.Observaciones AS ComercializadorOrganizadorDescripcion
	                ,ComercializadorGOrganizador.Interno AS ComercializadorGOrganizadorInterno
	                ,ComercializadorGOrganizador.Descripcion AS ComercializadorGOrganizadorDescripcion
                FROM SRTComercializador Comercializador
                LEFT JOIN ReferenteDatos Referente
	                ON Referente.Interno=Comercializador.ReferenteDatosInterno
                INNER JOIN SRTComercializadoresOrganizadores ComercializadorOrganizador ON Comercializador.SRTComercializadorOrganizadorInterno = ComercializadorOrganizador.Interno
                INNER JOIN SRTComercializadoresGOrganizadores ComercializadorGOrganizador ON ComercializadorOrganizador.SRTComercializadorGOrganizadorInterno = ComercializadorGOrganizador.Interno");

            migrationBuilder.Sql(@"ALTER   VIEW [dbo].[vPoliza] AS
                SELECT Poliza.*
	                ,CONVERT(VARCHAR(MAX), (SELECT Poliza.Archivo AS '*' FOR XML PATH(''))) AS ArchivoBase64
	                ,dbo.DateToClarion(Poliza.Vigencia_Hasta) - dbo.DateToClarion(GetDate()) DiasParaVencimiento
	                ,Comercializador.CUIL Comercializador_CUIL
	                ,Comercializador.Matricula Comercializador_Matricula
	                ,Comercializador.Email Comercializador_Email
	                ,Comercializador.Telefono Comercializador_Telefono
	                ,Comercializador.Movil Comercializador_Movil
	                ,Comercializador.Referente_RazonSocial Comercializador_Referente_RazonSocial
	                ,FirmanteART.CUIL FirmanteART_CUIL
	                ,FirmanteART.Denominacion FirmanteART_Denominacion
	                ,FirmanteEmpleador.CUIL FirmanteEmpleador_CUIL
	                ,FirmanteEmpleador.Denominacion FirmanteEmpleador_Denominacion
	                ,ComercializadorOrganizador.Interno AS ComercializadorOrganizadorInterno
	                ,ComercializadorOrganizador.Observaciones AS ComercializadorOrganizadorDescripcion
	                ,ComercializadorGOrganizador.Interno AS ComercializadorGOrganizadorInterno
	                ,ComercializadorGOrganizador.Descripcion AS ComercializadorGOrganizadorDescripcion
                FROM SRTPoliza Poliza
                LEFT JOIN vComercializador Comercializador
	                ON Comercializador.SRTComercializadorInterno=Poliza.SRTComercializadorInterno
                LEFT JOIN vFirmante FirmanteART
	                ON FirmanteART.SRTFirmantePolizaInterno=Poliza.FirmanteARTInterno
                LEFT JOIN vFirmante FirmanteEmpleador
	                ON FirmanteEmpleador.SRTFirmantePolizaInterno=Poliza.FirmanteEmpleadorInterno
                INNER JOIN SRTComercializadoresOrganizadores ComercializadorOrganizador ON Comercializador.SRTComercializadorOrganizadorInterno = ComercializadorOrganizador.Interno
                INNER JOIN SRTComercializadoresGOrganizadores ComercializadorGOrganizador ON ComercializadorOrganizador.SRTComercializadorGOrganizadorInterno = ComercializadorGOrganizador.Interno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTComercializador_SRTComercializadoresOrganizadores_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador");

            migrationBuilder.DropTable(
                name: "SRTComercializadoresOrganizadores");

            migrationBuilder.DropTable(
                name: "SRTComercializadoresGOrganizadores");

            migrationBuilder.RenameColumn(
                name: "SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador",
                newName: "SRTOrganizadorComercializadorInterno");

            migrationBuilder.RenameIndex(
                name: "IX_SRTComercializador_SRTComercializadorOrganizadorInterno",
                table: "SRTComercializador",
                newName: "IX_SRTComercializador_SRTOrganizadorComercializadorInterno");

            migrationBuilder.CreateTable(
                name: "SRTGruposOrganizadores",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SRTGruposOrganizadores", x => x.Interno);
                });

            migrationBuilder.CreateTable(
                name: "SRTOrganizadoresComercializadores",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SRTGrupoOrganizadorInterno = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SRTOrganizadoresComercializadores", x => x.Interno);
                    table.ForeignKey(
                        name: "FK_SRTOrganizadoresComercializadores_SRTGruposOrganizadores_SRTGrupoOrganizadorInterno",
                        column: x => x.SRTGrupoOrganizadorInterno,
                        principalTable: "SRTGruposOrganizadores",
                        principalColumn: "Interno",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SRTOrganizadoresComercializadores_SRTGrupoOrganizadorInterno",
                table: "SRTOrganizadoresComercializadores",
                column: "SRTGrupoOrganizadorInterno");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTComercializador_SRTOrganizadoresComercializadores_SRTOrganizadorComercializadorInterno",
                table: "SRTComercializador",
                column: "SRTOrganizadorComercializadorInterno",
                principalTable: "SRTOrganizadoresComercializadores",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
