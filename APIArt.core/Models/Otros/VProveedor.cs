using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VProveedor
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Codigo { get; set; }

    public string? Cbu { get; set; }

    public int? RefProvSituacionIva { get; set; }

    public int? RefProveedorRubroInterno { get; set; }

    public int? RefProvFormasPagoInternoPreferida { get; set; }

    public int? ToleranciaVencimientoDias { get; set; }

    public string? Observaciones { get; set; }

    public string? TipoDocumento { get; set; }

    public double? NroDocumento { get; set; }

    public string? RazonSocial { get; set; }

    public string? EstadoClave { get; set; }

    public int? FechaNacimiento { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public string? Telefonos { get; set; }

    public string? Email { get; set; }

    public string? ActividadPrincipal { get; set; }

    public int? IdActividadPrincipal { get; set; }

    public double? IdPersona { get; set; }

    public string? TipoPersona { get; set; }

    public string? TipoClave { get; set; }

    public int ReferenteDatosInterno { get; set; }
}
