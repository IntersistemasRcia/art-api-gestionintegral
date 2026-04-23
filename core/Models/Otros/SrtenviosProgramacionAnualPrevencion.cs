using System;
using System.Collections.Generic;

namespace core.Models;

public partial class SrtenviosProgramacionAnualPrevencion
{
    public int Interno { get; set; }

    public string? ArchivoTipo { get; set; }

    public string? ArchivoNombre { get; set; }

    public DateTime? EnvioFechaHora { get; set; }

    public byte? EnvioSecuencia { get; set; }
}
