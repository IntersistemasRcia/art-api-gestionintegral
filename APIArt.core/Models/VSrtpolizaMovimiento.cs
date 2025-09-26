using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSrtpolizaMovimiento
{
    public int Interno { get; set; }

    public int? SrtpolizaInterno { get; set; }

    public int? PdmId { get; set; }

    public int? OperacionCodigo { get; set; }

    public DateTime? OperacionFecha { get; set; }

    public string? SrtpdmDescripcionbreve { get; set; }
}
