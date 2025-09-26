using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Srtlocalidad
{
    public int Interno { get; set; }

    public string Nombre { get; set; } = null!;

    public int ProvinciaDgi { get; set; }

    public int ProvinciaId { get; set; }

    public string Codigo { get; set; } = null!;

    public string? NombreProvincia { get; set; }

    public string? NombreCompleto { get; set; }

    public int? CodPostal { get; set; }
}
