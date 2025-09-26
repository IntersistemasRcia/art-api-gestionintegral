using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PeseseguimientoPr
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? EstablecimientoEmpresaCodigo { get; set; }

    public int? MedidaPreventivaNumero { get; set; }

    public DateOnly? VerificacionArtfecha { get; set; }

    public string? MedidaPreventivaCumplimiento { get; set; }
}
