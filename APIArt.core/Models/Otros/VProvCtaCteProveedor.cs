using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VProvCtaCteProveedor
{
    public int Interno { get; set; }

    public int? RefProveedorInterno { get; set; }

    public int? ProvOrdenPagoInterno { get; set; }

    public int? ProvComprobanteInterno { get; set; }

    public double? Cuit { get; set; }

    public string? RazonSocial { get; set; }

    public int? Codigo { get; set; }

    public int? Fecha { get; set; }

    public string? Tipo { get; set; }

    public string Letra { get; set; } = null!;

    public short Sucursal { get; set; }

    public int? Numero { get; set; }

    public double? Importe { get; set; }

    public int VencimientoFecha { get; set; }

    public double Saldo { get; set; }

    public int SaldadoFecha { get; set; }
}
