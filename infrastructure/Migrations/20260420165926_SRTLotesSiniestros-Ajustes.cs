using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SRTLotesSiniestrosAjustes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "SRTLotesSiniestros",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "NroSiniestroBaja",
                table: "SRTLotesSiniestros",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoEnvio",
                table: "SRTLotesSiniestros",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "SRTLotesSiniestros");

            migrationBuilder.DropColumn(
                name: "NroSiniestroBaja",
                table: "SRTLotesSiniestros");

            migrationBuilder.DropColumn(
                name: "TipoEnvio",
                table: "SRTLotesSiniestros");
        }
    }
}
