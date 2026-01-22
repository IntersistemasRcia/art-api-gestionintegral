using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTPolizaSRTComercializador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("SET IDENTITY_INSERT ReferenteDatos ON; INSERT INTO ReferenteDatos(Interno, RazonSocial, CUIT) VALUES (0,'',1); SET IDENTITY_INSERT ReferenteDatos OFF;");
            migrationBuilder.Sql("SET IDENTITY_INSERT SRTComercializador ON; INSERT INTO SRTComercializador(SRTComercializadorInterno, ReferenteDatosInterno, CUIL) VALUES (0,0,1); SET IDENTITY_INSERT SRTComercializador OFF;");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTPoliza_SRTComercializador_SRTComercializadorInterno",
                table: "SRTPoliza",
                column: "SRTComercializadorInterno",
                principalTable: "SRTComercializador",
                principalColumn: "SRTComercializadorInterno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTPoliza_SRTComercializador_SRTComercializadorInterno",
                table: "SRTPoliza");
        }
    }
}
