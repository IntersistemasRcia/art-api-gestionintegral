using System;
using System.Collections.Generic;

namespace APIArt.core.Models.Denuncias;

public partial class DenunciaInstanciaAuditorium
{
    public int Interno { get; set; }

    public int? DenInstInterno { get; set; }

    public DateTime? MovimientoFechaHora { get; set; }

    public string? Comentario { get; set; }

    public int? AuditorInterno { get; set; }

    public double? AuditorDocumento { get; set; }

    public string? AuditorNombre { get; set; }

    public string? AutorizacionEstado { get; set; }
}
