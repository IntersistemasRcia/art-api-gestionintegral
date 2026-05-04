using System;
using System.Collections.Generic;
using core.Models.Common;

namespace core.Models;

public partial class SvccExamenMedico : BaseModel
{
    public int? ActividadInterno { get; set; }

    public int? IdExamenDeclarado { get; set; }

    public int? IdExamen { get; set; }

    public DateOnly? FechaInsert { get; set; }
}

