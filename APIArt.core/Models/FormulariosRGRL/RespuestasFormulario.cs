using System;
using System.Collections.Generic;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class RespuestasFormulario
{
    public int Interno { get; set; }

    public int? InternoFormulario { get; set; }

    public int? InternoEstablecimiento { get; set; }

    public DateTime? CreacionFechaHora { get; set; }

    public DateTime? CompletadoFechaHora { get; set; }

    public DateTime? NotificacionFecha { get; set; }

    public int? InternoPresentacion { get; set; }

    public DateTime? FechaSrt { get; set; }
}
