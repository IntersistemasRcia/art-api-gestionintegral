using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PeseplanVisita
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? MedidaPreventivaNumero { get; set; }

    public int? EstablecimientoEmpresaCodigo { get; set; }

    public DateOnly? VisitaFecha { get; set; }

    public byte? VisitaMotivo { get; set; }

    public int? ContratoNumero { get; set; }

    public byte? VisitaNumero { get; set; }

    public byte? VisitaResultado { get; set; }
}
