using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class TasasUniforme
{
    public int Interno { get; set; }

    public int? CoberturaPeriodoDesde { get; set; }

    public int? CoberturaPeriodoHasta { get; set; }

    public decimal? Porcentaje { get; set; }
}
