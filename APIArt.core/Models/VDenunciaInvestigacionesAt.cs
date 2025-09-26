using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VDenunciaInvestigacionesAt
{
    public int DenInterno { get; set; }

    public int? DenDenunciaNro { get; set; }

    public double? DenSiniestroNro { get; set; }

    public string? DenSiniestroTipo { get; set; }

    public double? DenEmpCuit { get; set; }

    public string? DenEmpRazonSocial { get; set; }

    public double? DenAfiCuil { get; set; }

    public string? DenAfiNombre { get; set; }

    public int DenSinInterno { get; set; }

    public int? DenSinRoamnumero { get; set; }

    public short? DenSinRoamanio { get; set; }

    public string? RoamnumeroAnio { get; set; }

    public short? DenSinRoaminterno { get; set; }

    public int? InvAtInterno { get; set; }

    public DateOnly? InvAtRealizada { get; set; }

    public int InvAtTipo { get; set; }

    public string? InvAtEstado { get; set; }

    public string InvAtEstadoDescripcion { get; set; } = null!;

    public int Prioridad { get; set; }

    public string? RefRoamRoamdetalle { get; set; }
}
