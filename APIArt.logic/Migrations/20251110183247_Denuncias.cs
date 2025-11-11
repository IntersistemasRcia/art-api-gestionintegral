using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIArt.logic.Migrations
{
    /// <inheritdoc />
    public partial class Denuncias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {            
            migrationBuilder.AlterColumn<int>(
                name: "Denuncia",
                table: "DenunciaSiniestro",
                type: "int",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "DenunciaSiniestro",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "DenunciaSiniestro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "DenunciaSiniestro",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "DenunciaSiniestro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "DenunciaSiniestro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "DenunciaSiniestro",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "DenunciaSiniestro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Denuncia",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Denuncia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Denuncia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "Denuncia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "Denuncia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DenunciaCanalIngresoInterno",
                table: "Denuncia",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Estado",
                table: "Denuncia",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Denuncia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Denuncia",
                type: "nvarchar(max)",
                nullable: true);
            
            migrationBuilder.CreateTable(
                name: "DenunciaCanalIngreso",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenunciaCanalIngreso", x => x.Interno);
                });

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT DenunciaCanalIngreso ON;
                INSERT INTO DenunciaCanalIngreso (Interno, Descripcion, CreatedAt, CreatedBy) VALUES (0, 'Sin especificar', GETDATE(), 'migration');
                SET IDENTITY_INSERT DenunciaCanalIngreso OFF;
                ");

            migrationBuilder.Sql(@"UPDATE Denuncia SET DenunciaCanalIngresoInterno = 0, Estado = 0 WHERE DenunciaCanalIngresoInterno IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DenunciaSiniestro_Denuncia",
                table: "DenunciaSiniestro",
                column: "Denuncia");

            migrationBuilder.CreateIndex(
                name: "IX_Denuncia_DenunciaCanalIngresoInterno",
                table: "Denuncia",
                column: "DenunciaCanalIngresoInterno");
            
            migrationBuilder.AddForeignKey(
                name: "FK_Denuncia_DenunciaCanalIngreso_DenunciaCanalIngresoInterno",
                table: "Denuncia",
                column: "DenunciaCanalIngresoInterno",
                principalTable: "DenunciaCanalIngreso",
                principalColumn: "Interno",
                onDelete: ReferentialAction.Cascade);     
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {           
            migrationBuilder.DropForeignKey(
                name: "FK_Denuncia_DenunciaCanalIngreso_DenunciaCanalIngresoInterno",
                table: "Denuncia");
            
            migrationBuilder.DropTable(
                name: "DenunciaCanalIngreso");

            migrationBuilder.DropIndex(
                name: "IX_Denuncia_DenunciaCanalIngresoInterno",
                table: "Denuncia");
            
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "DenunciaCanalIngresoInterno",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Denuncia");
            
            migrationBuilder.AlterColumn<double>(
                name: "Denuncia",
                table: "DenunciaSiniestro",
                type: "float",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");            
        }
    }
}
