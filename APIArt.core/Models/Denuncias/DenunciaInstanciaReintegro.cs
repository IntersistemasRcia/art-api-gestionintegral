using System;
using System.Collections.Generic;

namespace APIArt.core.Models.Denuncias;

public partial class DenunciaInstanciaReintegro
{
    public int Interno { get; set; }

    public int? DenInstInterno { get; set; }

    public double? SolicitanteCuit { get; set; }

    public DateOnly? AccidenteFecha { get; set; }

    public byte? Cheque { get; set; }

    public byte? Acreditacion { get; set; }

    public string? Beneficiario { get; set; }

    public string? TipoDeCuenta { get; set; }

    public string? NroCuenta { get; set; }

    public decimal? Totales { get; set; }
}
