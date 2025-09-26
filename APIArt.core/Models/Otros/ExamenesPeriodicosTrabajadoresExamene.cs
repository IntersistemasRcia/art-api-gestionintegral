using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ExamenesPeriodicosTrabajadoresExamene
{
    public int Interno { get; set; }

    public int? ExamenesPeriodicosInterno { get; set; }

    public int? ExamenesPeriodicosTrabajadoresInterno { get; set; }

    public int? RefExamenesPeriodicosTiposInterno { get; set; }

    public DateTime? Realizacion { get; set; }

    public string? Resultado { get; set; }

    public DateOnly? PrestadorEntregaResultados { get; set; }

    public DateOnly? Recitacion { get; set; }

    public DateOnly? PrestadorAlerta { get; set; }

    public DateOnly? AuditoriaAlerta { get; set; }

    public DateOnly? RecitacionAlerta { get; set; }

    public DateOnly? RecitacionRealizacionAlerta { get; set; }

    public DateOnly? EmpleadorResultadosAlerta { get; set; }

    public int? MovimientoUsuarioInterno { get; set; }

    public DateTime? MovimientoFechaHora { get; set; }
}
