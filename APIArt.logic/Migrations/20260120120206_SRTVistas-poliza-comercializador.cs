using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTVistaspolizacomercializador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        }
    }
}
