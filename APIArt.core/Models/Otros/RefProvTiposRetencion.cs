using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProvTiposRetencion
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

    public double? Porcentaje { get; set; }

    public string? Observaciones { get; set; }
}
