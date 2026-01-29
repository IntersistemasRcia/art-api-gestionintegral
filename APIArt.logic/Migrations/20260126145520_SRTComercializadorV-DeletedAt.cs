using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTComercializadorVDeletedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER   VIEW [dbo].[vComercializador] AS
                SELECT Comercializador.SRTComercializadorInterno
					,Comercializador.CUIL
					,Comercializador.Matricula
					,Comercializador.Email
					,Comercializador.Telefono
					,Comercializador.Movil
					,Comercializador.ReferenteDatosInterno
					,Comercializador.CanalInterviniente
					,Comercializador.InicioFecha
					,Comercializador.BajaFecha
					,Comercializador.Comision
					,Comercializador.AplicaIVA
					,Comercializador.ServiciosAdicionales
					,Comercializador.SRTComercializadorOrganizadorInterno
					,Comercializador.DeletedAt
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
