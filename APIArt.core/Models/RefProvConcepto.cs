using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProvConcepto
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

    public string? Tipo { get; set; }

    public double? PorcentajeIva { get; set; }

    public int? RefProvMovimientosTipoInterno { get; set; }

    public string? Observaciones { get; set; }
}
