using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class AfipDeterminativa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AFIPArchivoDeterminativasInterno",
                table: "AfipDeterminativa",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "CuotaFijaVigente",
                table: "AfipDeterminativa",
                type: "decimal(9,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AFIPArchivoDeterminativasInterno",
                table: "AfipDeterminativa");

            migrationBuilder.DropColumn(
                name: "CuotaFijaVigente",
                table: "AfipDeterminativa");
        }
    }
}
