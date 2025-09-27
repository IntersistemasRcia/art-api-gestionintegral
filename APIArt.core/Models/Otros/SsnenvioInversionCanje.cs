using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioInversionCanje
{
    public int Interno { get; set; }

    public int? SsnenvInvInterno { get; set; }

    public int? SsninvCanInterno { get; set; }

    public int? SsninvInterno { get; set; }

    public string? TipoEspecieA { get; set; }

    public string? CodigoEspecieA { get; set; }

    public decimal? CantEspeciesA { get; set; }

    public string? CodigoAfectacionA { get; set; }

    public string? TipoValuacionA { get; set; }

    public DateOnly? FechaVta { get; set; }

    public decimal? PrecioVta { get; set; }

    public string? TipoEspecieB { get; set; }

    public string? CodigoEspecieB { get; set; }

    public decimal? CantEspeciesB { get; set; }

    public string? CodigoAfectacionB { get; set; }

    public string? TipoValuacionB { get; set; }

    public DateOnly? FechaVtb { get; set; }

    public decimal? PrecioVtb { get; set; }

    public DateOnly? FechaMovimiento { get; set; }

    public DateOnly? FechaLiquidacion { get; set; }
}
