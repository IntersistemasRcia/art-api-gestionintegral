using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class DinerariaCabecera
{
    public int Interno { get; set; }

    public double? SiniestroNumero { get; set; }

    public int? CodigoSrt { get; set; }

    public string? SiniestroTipo { get; set; }

    public int? CreacionFecha { get; set; }

    public int? CreacionHora { get; set; }

    public double? CreacionOperador { get; set; }
}
