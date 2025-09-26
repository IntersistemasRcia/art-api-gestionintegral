using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ReferenteDomicilio
{
    public int DomiciliosId { get; set; }

    public int? PersonasId { get; set; }

    public string? Calle { get; set; }

    public int? CodigoPostal { get; set; }

    public string? Provincia { get; set; }

    public string? Direccion { get; set; }

    public string? EstadoDomicilio { get; set; }

    public int? IdProvincia { get; set; }

    public string? Localidad { get; set; }

    public int? Numero { get; set; }

    public string? TipoDomicilio { get; set; }
}
