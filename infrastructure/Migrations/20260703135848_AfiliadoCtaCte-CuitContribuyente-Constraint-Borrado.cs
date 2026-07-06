using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class AfiliadoCtaCteCuitContribuyenteConstraintBorrado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AfiliadoCuentaCorriente_AfiliadoDatos_CuitAportante",
                table: "AfiliadoCuentaCorriente");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AfiliadoDatos_CUIL",
                table: "AfiliadoDatos");

            migrationBuilder.DropIndex(
                name: "IX_AfiliadoCuentaCorriente_CuitAportante",
                table: "AfiliadoCuentaCorriente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_AfiliadoDatos_CUIL",
                table: "AfiliadoDatos",
                column: "CUIL");

            migrationBuilder.CreateIndex(
                name: "IX_AfiliadoCuentaCorriente_CuitAportante",
                table: "AfiliadoCuentaCorriente",
                column: "CuitAportante",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AfiliadoCuentaCorriente_AfiliadoDatos_CuitAportante",
                table: "AfiliadoCuentaCorriente",
                column: "CuitAportante",
                principalTable: "AfiliadoDatos",
                principalColumn: "CUIL");
        }
    }
}
