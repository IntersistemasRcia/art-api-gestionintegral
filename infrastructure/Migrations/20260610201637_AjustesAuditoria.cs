using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace core.Migrations
{
    /// <inheritdoc />
    public partial class AjustesAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SVCCDenunciaDetalle",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SVCCDenuncia",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SRTPolizasHistorial",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SRTPoliza",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SRTComercializadoresOrganizadores",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SRTComercializadoresGOrganizadores",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SRTComercializadorAsociados",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "SRTComercializador",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "InteresesEmpleadoresVencimientos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "InteresesEmpleadoresVencimientos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedObs",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "InteresesEmpleadoresVencimientos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "InteresesEmpleadoresVencimientos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "InteresesEmpleadoresVencimientos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaSiniestro",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaInstancia",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaEstadoTrabajador",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaContactoInicial",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "DenunciaCanalIngreso",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "Denuncia",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<Guid>(
                name: "GUID",
                table: "CertificadosCoberturaLog",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.CreateTable(
                name: "InteresesPorMora",
                columns: table => new
                {
                    Interno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaDesde = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaHasta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InteresMensual = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    InteresDiario = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    Norma = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedObs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GUID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InteresesPorMora", x => x.Interno);
                });

            migrationBuilder.Sql(@"
                Insert into InteresesPorMora (FechaDesde, FechaHasta, InteresMensual, InteresDiario, Norma) values 
('1-7-2025','31-12-2999',2.75,0.091667,'R (MEC) 823/2025'),
('1-3-2025','30-6-2025',4,0.133333,'R (ME) 3/2024'),
('1-2-2025','28-2-2025',7.26,0.242,'R (ME) 3/2024'),
('1-12-2024','31-1-2025',7.47,0.249,'R (ME) 3/2024'),
('1-10-2024','30-11-2024',6.41,0.213667,'R (ME) 3/2024'),
('1-8-2024','30-9-2024',6.41,0.213667,'R (ME) 3/2024'),
('1-6-2024','31-7-2024',6.41,0.213667,'R (ME) 3/2024'),
('1-4-2024','31-5-2024',12.07,0.402333,'R (ME) 3/2024'),
('1-2-2024','31-3-2024',15.27,0.509,'R (ME) 3/2024'),
('1-9-2022','31-1-2024',5.91,0.197,'R (ME) 559/2022'),
('1-7-2022','31-8-2022',4.25,0.141667,'R (MH) 598/2019'),
('1-4-2022','30-6-2022',3.72,0.124,'R (MH) 598/2019'),
('1-1-2022','31-3-2022',3.35,0.111667,'R (MH) 598/2019'),
('1-10-2021','31-12-2021',3.35,0.111667,'R (MH) 598/2019'),
('1-7-2021','30-9-2021',3.35,0.111667,'R (MH) 598/2019'),
('1-4-2021','30-6-2021',3.35,0.111667,'R (MH) 598/2019'),
('1-1-2021','31-3-2021',3.35,0.111667,'R (MH) 598/2019'),
('1-10-2020','31-12-2020',3.02,0.100667,'R (MH) 598/2019'),
('1-7-2020','30-9-2020',2.76,0.092,'R (MH) 598/2019'),
('1-4-2020','30-6-2020',2.5,0.083333,'R (MH) 598/2019'),
('1-1-2020','31-3-2020',3.6,0.12,'R (MH) 598/2019'),
('1-10-2019','31-12-2019',5.34,0.178,'R (MH) 598/2019'),
('1-8-2019','30-9-2019',4.73,0.157667,'R (MH) 598/2019'),
('1-7-2019','31-7-2019',4.73,0.157667,'R (MH) 50/2019'),
('1-4-2019','30-6-2019',3.76,0.125333,'R (MH) 50/2019'),
('1-3-2019','31-3-2019',4.5,0.15,'R (MH) 50/2019'),
('1-1-2011','28-2-2019',3,0.1,'R (MEyFP) 841/2010'),
('1-7-2006','31-12-2010',2,0.066667,'R (MEyOSP) 492/2006'),
('1-9-2004','30-6-2006',1.5,0.05,'R (MEyOSP) 578/2004'),
('1-6-2004','31-8-2004',2,0.066667,'R (MEyOSP) 314/2004'),
('1-2-2003','31-5-2004',3,0.1,'R (MEtOSP) 36/2003'),
('1-7-2002','31-1-2003',4,0.133333,'R (MEyOSP) 110/2002'),
('1-10-1998','30-6-2002',3,0.1,'R (MEyOSP) 1253/1998'),
('3-4-1998','30-9-1998',2,0.066667,'R (MEyOSP) 366/1998'),
('1-12-1996','2-4-1998',2,0.066667,'R (MEyOSP) 459/1996'),
('1-12-1991','30-11-1996',3,0.1,'R (SIP) 22/1991'),
('31-8-1991','30-11-1991',4,0.133333,'R (SIP) 92/1991'),
('2-4-1991','30-8-1991',7,0.233333,'R (SIP) 25/1991'),
('10-9-1990','1-4-1991',15,0.5,'R (SFP) 59/1990'),
('29-8-1990','9-9-1990',1.5,0.05,'R (SFP) 60/1990'),
('24-7-1990','28-8-1990',1.5,0.05,'R (SFP) 36/1990'),
('1-1-1901','23-7-1990',2,0.066667,'R (SH) 10/1988');");

            migrationBuilder.Sql(@"
                Insert into InteresesEmpleadoresVencimientos (Periodo, Vencimiento0a3, Vencimiento4a6, Vencimiento7a9) values 
(201912,'2020-1-9','2020-1-10','2020-1-13'),
(202001,'2020-2-10','2020-2-11','2020-2-12'),
(202002,'2020-3-9','2020-3-10','2020-3-11'),
(202003,'2020-4-13','2020-4-14','2020-4-15'),
(202004,'2020-5-11','2020-5-12','2020-5-13'),
(202005,'2020-6-9','2020-6-10','2020-6-11'),
(202006,'2020-7-13','2020-7-14','2020-7-15'),
(202007,'2020-8-10','2020-8-11','2020-8-12'),
(202008,'2020-9-9','2020-9-10','2020-9-11'),
(202009,'2020-10-9','2020-10-13','2020-10-14'),
(202010,'2020-11-9','2020-11-10','2020-11-11'),
(202011,'2020-12-9','2020-12-10','2020-12-11'),
(202012,'2021-1-11','2021-1-12','2021-1-13'),
(202101,'2021-2-9','2021-2-10','2021-2-11'),
(202102,'2021-3-9','2021-3-10','2021-3-11'),
(202103,'2021-4-9','2021-4-12','2021-4-13'),
(202104,'2021-5-10','2021-5-11','2021-5-12'),
(202105,'2021-6-9','2021-6-10','2021-6-11'),
(202106,'2021-7-12','2021-7-13','2021-7-14'),
(202107,'2021-8-9','2021-8-10','2021-8-11'),
(202108,'2021-9-9','2021-9-10','2021-9-13'),
(202109,'2021-10-12','2021-10-13','2021-10-14'),
(202110,'2021-11-9','2021-11-10','2021-11-11'),
(202111,'2021-12-9','2021-12-10','2021-12-13'),
(202112,'2022-1-10','2022-1-11','2022-1-12'),
(202201,'2022-2-9','2022-2-10','2022-2-11'),
(202202,'2022-3-9','2022-3-10','2022-3-11'),
(202203,'2022-4-11','2022-4-12','2022-4-13'),
(202204,'2022-5-9','2022-5-10','2022-5-11'),
(202205,'2022-6-9','2022-6-10','2022-6-13'),
(202206,'2022-7-11','2022-7-12','2022-7-13'),
(202207,'2022-8-9','2022-8-10','2022-8-11'),
(202208,'2022-9-9','2022-9-12','2022-9-13'),
(202209,'2022-10-11','2022-10-12','2022-10-13'),
(202210,'2022-11-9','2022-11-10','2022-11-11'),
(202211,'2022-12-12','2022-12-13','2022-12-14'),
(202212,'2023-1-9','2023-1-10','2023-1-11'),
(202301,'2023-2-9','2023-2-10','2023-2-13'),
(202302,'2023-3-9','2023-3-10','2023-3-13'),
(202303,'2023-4-10','2023-4-11','2023-4-12'),
(202304,'2023-5-9','2023-5-10','2023-5-11'),
(202305,'2023-6-9','2023-6-12','2023-6-13'),
(202306,'2023-7-10','2023-7-11','2023-7-12'),
(202307,'2023-8-9','2023-8-10','2023-8-11'),
(202308,'2023-9-11','2023-9-12','2023-9-13'),
(202309,'2023-10-9','2023-10-10','2023-10-11'),
(202310,'2023-11-9','2023-11-10','2023-11-13'),
(202311,'2023-12-11','2023-12-12','2023-12-13'),
(202312,'2024-1-11','2024-1-12','2024-1-15'),
(202401,'2024-2-9','2024-2-14','2024-2-15'),
(202402,'2024-3-11','2024-3-12','2024-3-13'),
(202403,'2024-4-9','2024-4-10','2024-4-11'),
(202404,'2024-5-9','2024-5-10','2024-5-13'),
(202405,'2024-6-10','2024-6-11','2024-6-12'),
(202406,'2024-7-10','2024-7-11','2024-7-12'),
(202407,'2024-8-9','2024-8-12','2024-8-13'),
(202408,'2024-9-9','2024-9-10','2024-9-11'),
(202409,'2024-10-9','2024-10-10','2024-10-14'),
(202410,'2024-11-11','2024-11-12','2024-11-13'),
(202411,'2024-12-9','2024-12-10','2024-12-11'),
(202412,'2025-1-9','2025-1-10','2025-1-13'),
(202501,'2025-2-10','2025-2-11','2025-2-12'),
(202502,'2025-3-10','2025-3-11','2025-3-12'),
(202503,'2025-4-9','2025-4-10','2025-4-11'),
(202504,'2025-5-9','2025-5-12','2025-5-13'),
(202505,'2025-6-9','2025-6-10','2025-6-11'),
(202506,'2025-7-10','2025-7-11','2025-7-14'),
(202507,'2025-8-11','2025-8-12','2025-8-13'),
(202508,'2025-9-9','2025-9-10','2025-9-11'),
(202509,'2025-10-9','2025-10-10','2025-10-13'),
(202510,'2025-11-10','2025-11-11','2025-11-12'),
(202511,'2025-12-9','2025-12-10','2025-12-11'),
(202512,'2026-1-9','2026-1-12','2026-1-13'),
(202601,'2026-2-9','2026-2-10','2026-2-11'),
(202602,'2026-3-9','2026-3-10','2026-3-11'),
(202603,'2026-4-9','2026-4-10','2026-4-13'),
(202604,'2026-5-11','2026-5-12','2026-5-13'),
(202605,'2026-6-9','2026-6-10','2026-6-11'),
(202606,'2026-7-10','2026-7-13','2026-7-14'),
(202607,'2026-8-10','2026-8-11','2026-8-12'),
(202608,'2026-9-9','2026-9-10','2026-9-11'),
(202609,'2026-10-9','2026-10-12','2026-10-13'),
(202610,'2026-11-9','2026-11-10','2026-11-11'),
(202611,'2026-12-9','2026-12-10','2026-12-11');
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InteresesPorMora");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SVCCDenunciaDetalle");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SVCCDenuncia");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SRTPolizasHistorial");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SRTPoliza");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SRTComercializadoresOrganizadores");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SRTComercializadoresGOrganizadores");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SRTComercializadorAsociados");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "SRTComercializador");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "DeletedObs",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "InteresesEmpleadoresVencimientos");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaSiniestro");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaInstancia");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaEstadoTrabajador");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaContactoInicial");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "DenunciaCanalIngreso");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "Denuncia");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "CertificadosCoberturaLog");
        }
    }
}
