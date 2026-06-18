using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class AfiliadoCuentaCorriente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "Afi_PorCUIL",
                table: "AfiliadoDatos");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "AfiliadoDatos",
                type: "nchar(100)",
                fixedLength: true,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nchar(100)",
                oldFixedLength: true,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DocTipo",
                table: "AfiliadoDatos",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "DocNumero",
                table: "AfiliadoDatos",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "CUIL",
                table: "AfiliadoDatos",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AfiliadoDatos_CUIL",
                table: "AfiliadoDatos",
                column: "CUIL");

            migrationBuilder.CreateIndex(
                name: "Afi_PorCUIL",
                table: "AfiliadoDatos",
                column: "CUIL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AfiliadoCuentaCorriente_CuitAportante",
                table: "AfiliadoCuentaCorriente",
                column: "CuitAportante");

            migrationBuilder.Sql(@"SELECT * INTO [ARTHistorico].[dbo].[AfiliadoCuentaCoriente] FROM [ART].[dbo].[AfiliadoCuentaCorriente] WHERE CuitAportante NOT IN (SELECT CUIL FROM AfiliadoDatos)");

            migrationBuilder.Sql(@"DELETE FROM AfiliadoCuentaCorriente WHERE CuitAportante NOT IN (SELECT CUIL FROM AfiliadoDatos)");

            migrationBuilder.AddForeignKey(
                name: "FK_AfiliadoCuentaCorriente_AfiliadoDatos_CuitAportante",
                table: "AfiliadoCuentaCorriente",
                column: "CuitAportante",
                principalTable: "AfiliadoDatos",
                principalColumn: "CUIL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AfiliadoCuentaCorriente_AfiliadoDatos_CuitAportante",
                table: "AfiliadoCuentaCorriente");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AfiliadoDatos_CUIL",
                table: "AfiliadoDatos");

            migrationBuilder.DropIndex(
                name: "Afi_PorCUIL",
                table: "AfiliadoDatos");

            migrationBuilder.DropIndex(
                name: "IX_AfiliadoCuentaCorriente_CuitAportante",
                table: "AfiliadoCuentaCorriente");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "AfiliadoDatos",
                type: "nchar(100)",
                fixedLength: true,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nchar(100)",
                oldFixedLength: true,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DocTipo",
                table: "AfiliadoDatos",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<double>(
                name: "DocNumero",
                table: "AfiliadoDatos",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<double>(
                name: "CUIL",
                table: "AfiliadoDatos",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.CreateIndex(
                name: "Afi_PorCUIL",
                table: "AfiliadoDatos",
                column: "CUIL",
                unique: true,
                filter: "[CUIL] IS NOT NULL");
        }
    }
}
