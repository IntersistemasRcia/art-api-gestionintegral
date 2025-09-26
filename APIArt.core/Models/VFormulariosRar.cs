using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VFormulariosRar
{
    public int Interno { get; set; }

    public int InternoEstablecimiento { get; set; }

    public int CantTrabajadoresExpuestos { get; set; }

    public int CantTrabajadoresNoExpuestos { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int? InternoPresentacion { get; set; }

    public double? Cuit { get; set; }

    public string? EmpleadorRazonSocial { get; set; }

    public int? EstablecimientoNumero { get; set; }

    public string? EstablecimientoDescripcion { get; set; }
}
