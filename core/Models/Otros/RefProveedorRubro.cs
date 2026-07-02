using System;
using System.Collections.Generic;

namespace core.Models;

public partial class RefProveedorRubro
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? Descripcion { get; set; }

    public int? RefProveedorRubroTipoInterno { get; set; }

    public string? Observaciones { get; set; }
}
