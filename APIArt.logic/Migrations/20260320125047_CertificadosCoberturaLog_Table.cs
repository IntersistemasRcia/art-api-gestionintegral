using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class CertificadosCoberturaLog_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CertificadosCoberturaLog",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CuitEmpleador = table.Column<long>(type: "bigint", nullable: false),
                    Poliza = table.Column<long>(type: "bigint", nullable: false),
                    RazonSocial = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    Destinatario = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    TipoCertificado = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    DeletedObs = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificadosCoberturaLog", x => x.Interno);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificadosCoberturaLog_CuitEmpleador",
                table: "CertificadosCoberturaLog",
                column: "CuitEmpleador");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CertificadosCoberturaLog");
        }
    }
}
