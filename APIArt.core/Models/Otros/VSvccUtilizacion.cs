using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccUtilizacion
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdUtilizacion { get; set; }

    public int? UsoOrigen { get; set; }

    public int? ModoDeEmpleo { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? SrtsvcctuoDescripcion { get; set; }

    public string? SrtsvcctmeDescripcion { get; set; }
}
