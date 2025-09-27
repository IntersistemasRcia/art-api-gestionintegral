using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrthospitalesPublico
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public double Cuit { get; set; }

    public string? Domicilio { get; set; }

    public decimal Altura { get; set; }

    public int Localidadesid { get; set; }

    public int Codigopostal { get; set; }
}
