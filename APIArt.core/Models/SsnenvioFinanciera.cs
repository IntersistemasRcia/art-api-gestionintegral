using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioFinanciera
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public int? SsnfinInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? Caja { get; set; }

    public decimal? ReasegRetroCtaCte { get; set; }

    public decimal? ImpInt { get; set; }

    public decimal? ImpValAgregado { get; set; }

    public decimal? SuperSegSalud { get; set; }

    public decimal? ServSociales { get; set; }

    public decimal? SuperSegNacion { get; set; }

    public decimal? OtrosImp { get; set; }

    public decimal? SinLiqPagar { get; set; }

    public decimal? RescatesApagar { get; set; }

    public decimal? RentasVencApagar { get; set; }

    public decimal? Otros { get; set; }

    public decimal? JuiciosTramiteCierreMes { get; set; }
}
