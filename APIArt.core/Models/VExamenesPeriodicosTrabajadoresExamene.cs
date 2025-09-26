using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VExamenesPeriodicosTrabajadoresExamene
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

    public int? NumeroUnico { get; set; }

    public string? ResultadoDescripcion { get; set; }

    public string? RefExaPerTipDescripcion { get; set; }

    public int? ExaPerTraInterno { get; set; }

    public int? ExaPerTraExamenesPeriodicosInterno { get; set; }

    public double? ExaPerTraCuil { get; set; }

    public string? ExaPerTraNombre { get; set; }

    public string? ExaPerTraSector { get; set; }

    public DateTime? ExaPerTraIngreso { get; set; }

    public DateTime? ExaPerTraFinalizacion { get; set; }

    public short? ExaPerTraExposicionHoras { get; set; }

    public int? ExaPerTraAgenteCodigo { get; set; }

    public string? ExaPerTraAccion { get; set; }

    public int? ExaPerTraOperador { get; set; }

    public string? ExaPerTraObservaciones { get; set; }

    public string? ExaPerTraAccionDescripcion { get; set; }

    public string? SrtsacDescripcion { get; set; }

    public double? AutDocDocumento { get; set; }

    public string? AutDocNombre { get; set; }
}
