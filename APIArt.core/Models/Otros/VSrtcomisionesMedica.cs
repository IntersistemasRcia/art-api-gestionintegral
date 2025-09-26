using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSrtcomisionesMedica
{
    public int Interno { get; set; }

    public string? Codigo { get; set; }

    public string? Nombre { get; set; }

    public bool? Homologa { get; set; }

    public bool? Tramitemedico { get; set; }

    public string? Asdireccion { get; set; }

    public int? Idprovincia { get; set; }

    public int? Asidlocalidad { get; set; }

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }

    public string? SrtpNombre { get; set; }

    public string? SrtlNombre { get; set; }
}
