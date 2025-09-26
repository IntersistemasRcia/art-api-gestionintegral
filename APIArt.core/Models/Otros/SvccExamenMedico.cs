using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccExamenMedico
{
    public int Interno { get; set; }

    public int? ActividadInterno { get; set; }

    public int? IdExamenDeclarado { get; set; }

    public int? IdExamen { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
