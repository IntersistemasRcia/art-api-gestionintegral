using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefObraSocial
{
    public int Interno { get; set; }

    public double? Rnos { get; set; }

    public string? Denominacion { get; set; }

    public string? Sigla { get; set; }

    public string? Domicilio { get; set; }

    public string? Localidad { get; set; }

    public string? Cp { get; set; }

    public string? Provincia { get; set; }

    public string? Telefono { get; set; }

    public string? OtrosTelefonos { get; set; }

    public string? EMail { get; set; }

    public string? Web { get; set; }

    public string? Organismo { get; set; }
}
