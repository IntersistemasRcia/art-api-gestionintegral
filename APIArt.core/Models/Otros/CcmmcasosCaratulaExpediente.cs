using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CcmmcasosCaratulaExpediente
{
    public int Interno { get; set; }

    public int CcmmcasosInterno { get; set; }

    public DateTime? EnvioFechaHora { get; set; }

    public DateTime? RespuestaFechaHora { get; set; }

    public double? EnvioNumeroAccidente { get; set; }

    public int? EnvioCodigoMotivo { get; set; }

    public string? EnvioContingencia { get; set; }

    public double? EnvioCuitCuilDamnificado { get; set; }

    public DateOnly? EnvioFechaNacimiento { get; set; }

    public int? EnvioTipoDocumentoDamnificado { get; set; }

    public double? EnvioNroDocumentoDamnificado { get; set; }

    public string? EnvioDomicilioDelDamnificado { get; set; }

    public int? EnvioCodPostal { get; set; }

    public int? EnvioCodigoLocalidad { get; set; }

    public int? EnvioCodigoProvincia { get; set; }

    public string? EnvioTelefono { get; set; }

    public string? EnvioCelular { get; set; }

    public string? EnvioEmail { get; set; }

    public string? EnvioRelato { get; set; }

    public string? EnvioComisionMedica { get; set; }

    public float? RespuestaCuitCuilDamnificado { get; set; }

    public string? RespuestaNombreyApellidoDamnificado { get; set; }

    public string? RespuestaDomicilio { get; set; }

    public int? RespuestaCodigoLocalidad { get; set; }

    public int? RespuestaCodigoProvincia { get; set; }

    public DateOnly? RespuestaCitacion { get; set; }

    public string? RespuestaExpediente { get; set; }

    public string? RespuestaComisionMedica { get; set; }
}
