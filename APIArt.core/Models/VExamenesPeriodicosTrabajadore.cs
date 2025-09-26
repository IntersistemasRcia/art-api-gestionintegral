using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VExamenesPeriodicosTrabajadore
{
    public int Interno { get; set; }

    public int? ExamenesPeriodicosInterno { get; set; }

    public double? Cuil { get; set; }

    public string? Nombre { get; set; }

    public string? Sector { get; set; }

    public DateTime? Ingreso { get; set; }

    public DateTime? Finalizacion { get; set; }

    public short? ExposicionHoras { get; set; }

    public int? AgenteCodigo { get; set; }

    public string? Accion { get; set; }

    public int? Operador { get; set; }

    public string? Observaciones { get; set; }

    public string? AccionDescripcion { get; set; }

    public string? SrtsacDescripcion { get; set; }

    public double? AutDocDocumento { get; set; }

    public string? AutDocNombre { get; set; }
}
