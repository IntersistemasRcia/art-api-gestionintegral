using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioProveedoresServiciosPago
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Codigop { get; set; }

    public string? TipoDeCuentap { get; set; }

    public string? Monedap { get; set; }

    public string? CodigoAfectacionp { get; set; }

    public int? SsnpspInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsnproSerInterno { get; set; }

    public int? SsntipCueInterno { get; set; }

    public string? NumeroDeCuenta { get; set; }

    public int? SsnmonInterno { get; set; }

    public int? SsnafeInterno { get; set; }

    public decimal? SaldoMonedaOrig { get; set; }

    public decimal? SaldoEnPesos { get; set; }

    public decimal? SaldoExtracto { get; set; }

    public string? Financiera { get; set; }
}
