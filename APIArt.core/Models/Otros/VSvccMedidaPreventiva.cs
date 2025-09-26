using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccMedidaPreventiva
{
    public int Interno { get; set; }

    public int? PuestoAfectadoInterno { get; set; }

    public int? IdMedidaPreventivaDeclarado { get; set; }

    public int? IdMedidaPreventiva { get; set; }

    public string? SrtsvcctmpDescripcion { get; set; }
}
