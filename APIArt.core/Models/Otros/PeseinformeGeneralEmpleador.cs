using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PeseinformeGeneralEmpleador
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? MuestraNumero { get; set; }

    public int? Igenumero { get; set; }

    public string? Igeestado { get; set; }

    public DateOnly? MuestraPeriodoDesde { get; set; }

    public DateOnly? MuestraPeriodoHasta { get; set; }
}
