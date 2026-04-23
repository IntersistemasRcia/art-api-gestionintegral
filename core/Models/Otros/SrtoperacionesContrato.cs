using System;
using System.Collections.Generic;

namespace core.Models;

public partial class SrtoperacionesContrato
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public string Tipooperacion { get; set; } = null!;

    public string Descripcionbreve { get; set; } = null!;
}
