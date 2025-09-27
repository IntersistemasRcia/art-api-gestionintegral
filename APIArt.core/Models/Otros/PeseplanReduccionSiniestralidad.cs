using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PeseplanReduccionSiniestralidad
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? EstablecimientoEmpresaCodigo { get; set; }

    public int? Prsnumero { get; set; }

    public string? Prstipo { get; set; }

    public DateOnly? PrssuscripcionFecha { get; set; }

    public int? MedidaPreventivaNumero { get; set; }

    public int? MedidaPreventivaClasificacion { get; set; }

    public int? AgenteMaterialCausante { get; set; }

    public int? FormaOcurrenciaDiagnostico { get; set; }

    public string? MedidaPreventivaDescripcion { get; set; }

    public DateOnly? EmpleadorFechaComprometida { get; set; }

    public DateOnly? VerificacionArtfecha { get; set; }
}
