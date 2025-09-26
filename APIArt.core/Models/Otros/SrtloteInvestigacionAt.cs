using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtloteInvestigacionAt
{
    public int Interno { get; set; }

    public int? InvestigacionAtinterno { get; set; }

    public int? InternoReferencia { get; set; }

    public string? RegistroTipo { get; set; }

    public DateOnly? ModificacionFecha { get; set; }

    public DateOnly? EnvioFecha { get; set; }

    public byte? EnvioSecuencia { get; set; }

    public string? Estado { get; set; }

    public string? Registro { get; set; }
}
