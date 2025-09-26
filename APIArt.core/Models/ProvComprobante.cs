using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvComprobante
{
    public int Interno { get; set; }

    public int? CargaFecha { get; set; }

    public int? CodigoAfip { get; set; }

    public string? Tipo { get; set; }

    public byte? EsMiPyMe { get; set; }

    public string? Letra { get; set; }

    public short? Sucursal { get; set; }

    public int? Numero { get; set; }

    public int? EmisionFecha { get; set; }

    public int? RefProveedorInterno { get; set; }

    public double? Importe { get; set; }

    public double? Cae { get; set; }

    public int? CaevencimientoFecha { get; set; }

    public int? VencimientoFecha { get; set; }

    public string? Estado { get; set; }

    public double? Saldo { get; set; }

    public int? SaldadoFecha { get; set; }

    public string? Observaciones { get; set; }
}
