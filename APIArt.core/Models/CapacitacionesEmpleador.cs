using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CapacitacionesEmpleador
{
    public int CapacitacionesEmpleadorId { get; set; }

    public long? Cuitempleador { get; set; }

    public int? CapacitacionesId { get; set; }

    public bool? Acredito { get; set; }

    public DateTime? FechaAcredito { get; set; }
}
