using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioInversionStockCheque202507040858
{
    public int Interno { get; set; }

    public int? SsnenvInvInterno { get; set; }

    public int? SsninvSchInterno { get; set; }

    public int? SsninvInterno { get; set; }

    public string? CodigoSgr { get; set; }

    public string? CodigoCheque { get; set; }

    public DateOnly? FechaEmision { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public string? Moneda { get; set; }

    public decimal? ValorNominal { get; set; }

    public decimal? ValorAdquisicion { get; set; }

    public string? EmisorGrupoEconomico { get; set; }

    public string? LibreDisponibilidad { get; set; }

    public string? EnCustodia { get; set; }

    public string? CodigoAfectacion { get; set; }

    public string? TipoTasa { get; set; }

    public decimal? Tasa { get; set; }

    public decimal? ValorContable { get; set; }

    public string? Financiera { get; set; }

    public DateOnly? FechaAdquisicion { get; set; }
}
