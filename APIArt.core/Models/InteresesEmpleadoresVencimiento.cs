using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InteresesEmpleadoresVencimiento
{
    public int Interno { get; set; }

    public int? Periodo { get; set; }

    public DateOnly? Vencimiento0a3 { get; set; }

    public DateOnly? Vencimiento4a6 { get; set; }

    public DateOnly? Vencimiento7a9 { get; set; }
}
