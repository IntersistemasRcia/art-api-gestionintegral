using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtenviosSiniestro
{
    public int Interno { get; set; }

    public int? EnviosInterno { get; set; }

    public int? DenunciaNumero { get; set; }

    public int? SiniestroInterno { get; set; }

    public string? Registro { get; set; }
}
