using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class NotificacionesModulos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_Notificaciones_Modulos_ModuloInterno",
                table: "Notificaciones",
                column: "ModuloInterno",
                principalTable: "Modulos",
                principalColumn: "Interno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notificaciones_Modulos_ModuloInterno",
                table: "Notificaciones");
        }
    }
}
