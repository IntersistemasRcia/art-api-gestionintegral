using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ProvCajaMovimiento
{
    public int Interno { get; set; }

    public int? ProvCajaProcesoInterno { get; set; }

    public int? RefFormaPagoInterno { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? Tipo { get; set; }

    public double? Importe { get; set; }

    public int? AutDocumentoInterno { get; set; }

    public double? ReferenteDatosCuit { get; set; }

    public int? ProvComprobanteInterno { get; set; }

    public string? Observaciones { get; set; }
}
