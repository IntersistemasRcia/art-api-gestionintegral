using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class GestionCabecera
{
    public int Interno { get; set; }

    public int? PrePolizaInterno { get; set; }

    public string? Origen { get; set; }

    public string? TipoOperacion { get; set; }

    public string? Estado { get; set; }

    public int? Fecha { get; set; }

    public int? Hora { get; set; }

    public double? Operador { get; set; }

    public double? Cuit { get; set; }

    public int? IdCotizacion { get; set; }
}
