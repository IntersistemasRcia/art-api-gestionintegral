using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProveedorCuentaCorriente
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public string? TipoMov { get; set; }

    public int? FechaMovimiento { get; set; }

    public string? Letra { get; set; }

    public int? Sucursal { get; set; }

    public int? Numero { get; set; }

    public double? Importe { get; set; }

    public int? NumeroRecibo { get; set; }

    public int? FechaRecibo { get; set; }

    public byte[]? Imagen { get; set; }
}
