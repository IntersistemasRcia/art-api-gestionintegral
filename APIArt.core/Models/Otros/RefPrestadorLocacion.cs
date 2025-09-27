using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefPrestadorLocacion
{
    public int Interno { get; set; }

    public int? PrestadorCodigo { get; set; }

    public int? LocalidadId { get; set; }

    public int? ProvinciaId { get; set; }
}
