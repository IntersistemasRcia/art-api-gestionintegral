using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioInversionCompra
{
    public int Interno { get; set; }

    public int? SsnenvInvInterno { get; set; }

    public int? SsninvComInterno { get; set; }

    public int? SsninvInterno { get; set; }

    public string? TipoEspecie { get; set; }

    public string? CodigoEspecie { get; set; }

    public decimal? CantEspecies { get; set; }

    public string? CodigoAfectacion { get; set; }

    public string? TipoValuacion { get; set; }

    public DateOnly? FechaMovimiento { get; set; }

    public DateOnly? FechaLiquidacion { get; set; }

    public decimal? PrecioCompra { get; set; }
}
