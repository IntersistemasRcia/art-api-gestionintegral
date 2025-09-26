using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InvestigacionAtmedida
{
    public int Interno { get; set; }

    public int? InvestigacionAtinterno { get; set; }

    public int? InvestigacionAtcausasInterno { get; set; }

    public DateOnly? Ejecucion { get; set; }

    public DateOnly? Verificacion { get; set; }

    public string? Descripcion { get; set; }
}
