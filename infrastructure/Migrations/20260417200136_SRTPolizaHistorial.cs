using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SRTPolizaHistorial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SRTPolizaHistorialInterno",
                table: "SRTPolizasHistorial",
                newName: "Interno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Interno",
                table: "SRTPolizasHistorial",
                newName: "SRTPolizaHistorialInterno");
        }
    }
}
