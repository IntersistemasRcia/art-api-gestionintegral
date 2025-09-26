using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccElementoProteccion
{
    public int Interno { get; set; }

    public int? PuestoAfectadoInterno { get; set; }

    public int? IdElementoDeProteccionDeclarado { get; set; }

    public int? IdElementoDeProteccion { get; set; }
}
