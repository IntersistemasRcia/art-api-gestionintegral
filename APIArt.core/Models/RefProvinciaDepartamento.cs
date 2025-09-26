using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProvinciaDepartamento
{
    public int? Codigo { get; set; }

    public string? Nombre { get; set; }

    public int? CodPostal { get; set; }

    public int? Provincia { get; set; }

    public string? LitProvincia { get; set; }

    public int Interno { get; set; }

    public string? NombreCompleto { get; set; }

    public string? Tipo { get; set; }
}
