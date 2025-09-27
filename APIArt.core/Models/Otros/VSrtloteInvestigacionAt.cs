using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSrtloteInvestigacionAt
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

    public string? ArchivoNombre { get; set; }

    public string? ArchivoDescripcion { get; set; }

    public string? Estado1 { get; set; }

    public double? InvAtSiniestroNumero { get; set; }

    public int? InvAtDenunciaNumero { get; set; }

    public int? InvAtRoamnumero { get; set; }

    public short? InvAtRoamanio { get; set; }

    public string? Roam { get; set; }
}
