using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefCcmmmotivo
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? Descripcion { get; set; }

    public byte? Activo { get; set; }
}
