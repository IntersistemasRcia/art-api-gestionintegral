using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PesedenunciasIncumplimiento
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? EstablecimientoEmpresaCodigo { get; set; }

    public int? ContratoNumero { get; set; }

    public string? DenunciaMotivoCodigo { get; set; }

    public DateOnly? NotificacionArtfecha { get; set; }

    public DateOnly? VerificacionFecha { get; set; }

    public DateOnly? RegularizacionFecha { get; set; }

    public string? Observaciones { get; set; }
}
