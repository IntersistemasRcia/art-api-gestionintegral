using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VFirmante
{
    public int SrtfirmantePolizaInterno { get; set; }

    public double? Cuil { get; set; }

    public string? Denominacion { get; set; }

    public int? ReferenteDatosInterno { get; set; }

    public string? ReferenteTipoDocumento { get; set; }

    public double? ReferenteNroDocumento { get; set; }

    public string? ReferenteRazonSocial { get; set; }

    public string? ReferenteEstadoClave { get; set; }

    public int? ReferenteFechaNacimiento { get; set; }

    public string? ReferenteDomicilioCalle { get; set; }

    public string? ReferenteDomicilioNro { get; set; }

    public string? ReferenteDomicilioPiso { get; set; }

    public string? ReferenteDomicilioDpto { get; set; }

    public string? ReferenteDomicilioEntreCalle1 { get; set; }

    public string? ReferenteDomicilioEntreCalle2 { get; set; }

    public string? ReferenteCodLocalidadSrt { get; set; }

    public int? ReferenteCodLocalidadPostal { get; set; }

    public string? ReferenteTelefonos { get; set; }

    public string? ReferenteEmail { get; set; }

    public string? ReferenteActividadPrincipal { get; set; }

    public int? ReferenteIdActividadPrincipal { get; set; }

    public double? ReferenteIdPersona { get; set; }

    public string? ReferenteTipoPersona { get; set; }

    public string? ReferenteTipoClave { get; set; }

    public int? ReferenteSrtlocalidadInterno { get; set; }
}
