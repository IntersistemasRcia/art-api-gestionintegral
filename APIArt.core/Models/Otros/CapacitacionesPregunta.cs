using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CapacitacionesPregunta
{
    public int CapacitacionesPreguntasId { get; set; }

    public int? CapacitacionesId { get; set; }

    public int? PreguntasId { get; set; }

    public int? Item { get; set; }

    public int? NroModulo { get; set; }
}
