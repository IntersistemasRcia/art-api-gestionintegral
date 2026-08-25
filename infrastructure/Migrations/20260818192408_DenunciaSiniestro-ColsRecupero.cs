using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class DenunciaSiniestroColsRecupero : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ObservacionPosibleRecupero",
                table: "DenunciaSiniestro",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PosibleRecupero",
                table: "DenunciaSiniestro",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ObservacionPosibleRecupero",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "PosibleRecupero",
                table: "DenunciaSiniestro");
        }
    }
}
