using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefDepartamento
{
    public int Interno { get; set; }

    public string? Denominacion { get; set; }

    public string? Nombre { get; set; }

    public int? Codigo { get; set; }

    public string? ProvinciaNombre { get; set; }

    public string? ProvinciaCodigo { get; set; }

    public double? ProvinciaInterseccion { get; set; }

    public string? Categoria { get; set; }

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }
}
