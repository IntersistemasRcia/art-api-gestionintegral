using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class SRTPolizaSRTComercializadorrel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTPoliza_SRTComercializador_SRTComercializadorInterno",
                table: "SRTPoliza");

            migrationBuilder.AlterColumn<int>(
                name: "SRTComercializadorInterno",
                table: "SRTPoliza",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SRTPoliza_SRTComercializador_SRTComercializadorInterno",
                table: "SRTPoliza",
                column: "SRTComercializadorInterno",
                principalTable: "SRTComercializador",
                principalColumn: "SRTComercializadorInterno",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SRTPoliza_SRTComercializador_SRTComercializadorInterno",
                table: "SRTPoliza");

            migrationBuilder.AlterColumn<int>(
                name: "SRTComercializadorInterno",
                table: "SRTPoliza",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_SRTPoliza_SRTComercializador_SRTComercializadorInterno",
                table: "SRTPoliza",
                column: "SRTComercializadorInterno",
                principalTable: "SRTComercializador",
                principalColumn: "SRTComercializadorInterno");
        }
    }
}
