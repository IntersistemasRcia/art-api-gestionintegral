using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class SVCCPresentacionAjuste : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<byte[]>(
            //    name: "ConstanciaArchivo",
            //    table: "SVCC_Presentacion",
            //    type: "varbinary(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "ConstanciaGUID",
            //    table: "SVCC_Presentacion",
            //    type: "nvarchar(max)",
            //    nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "ConstanciaArchivo",
            //    table: "SVCC_Presentacion");

            //migrationBuilder.DropColumn(
            //    name: "ConstanciaGUID",
            //    table: "SVCC_Presentacion");
        }
    }
}
