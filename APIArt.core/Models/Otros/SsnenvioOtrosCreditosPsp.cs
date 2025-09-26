using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioOtrosCreditosPsp
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Codigo { get; set; }

    public string? TipoDeCuenta { get; set; }

    public string? Moneda { get; set; }

    public string? CodigoAfectacion { get; set; }

    public int? SsnocpspInterno { get; set; }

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
