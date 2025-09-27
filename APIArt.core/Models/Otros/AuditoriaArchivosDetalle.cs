using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AuditoriaArchivosDetalle
{
    public int Interno { get; set; }

    public int? AuditoriaArchivosInterno { get; set; }

    public string? CampoNombre { get; set; }

    public string? CampoValor { get; set; }
}
