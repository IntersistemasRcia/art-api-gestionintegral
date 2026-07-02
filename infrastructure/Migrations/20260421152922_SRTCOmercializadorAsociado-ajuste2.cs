using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SRTCOmercializadorAsociadoajuste2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_SRTComercializadorAsociados_SRTComercializador_SRTComercializadorInterno1",
            //    table: "SRTComercializadorAsociados");

            //migrationBuilder.DropIndex(
            //    name: "IX_SRTComercializadorAsociados_SRTComercializadorInterno1",
            //    table: "SRTComercializadorAsociados");

            //migrationBuilder.DropColumn(
            //    name: "SRTComercializadorInterno1",
            //    table: "SRTComercializadorAsociados");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "SRTComercializadorInterno1",
            //    table: "SRTComercializadorAsociados",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_SRTComercializadorAsociados_SRTComercializadorInterno1",
            //    table: "SRTComercializadorAsociados",
            //    column: "SRTComercializadorInterno1");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_SRTComercializadorAsociados_SRTComercializador_SRTComercializadorInterno1",
            //    table: "SRTComercializadorAsociados",
            //    column: "SRTComercializadorInterno1",
            //    principalTable: "SRTComercializador",
            //    principalColumn: "SRTComercializadorInterno");
        }
    }
}
