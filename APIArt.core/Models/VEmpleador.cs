using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VEmpleador
{
    public int RefEmpInterno { get; set; }

    public double? Cuit { get; set; }

    public double? CuilFirmante1 { get; set; }

    public string? Nombre1 { get; set; }

    public double? CuilFirmante2 { get; set; }

    public string? Nombre2 { get; set; }

    public string? Comentario { get; set; }

    public int? PolizaNro { get; set; }

    public int? Ciiu { get; set; }

    public DateTime? NotificacionRgrl { get; set; }

    public int? Ciiusec1 { get; set; }

    public int? Ciiusec2 { get; set; }

    public byte? GrupoCiiu { get; set; }

    public DateOnly? VigenciaDesde { get; set; }

    public DateOnly? VigenciaHasta { get; set; }

    public int? ContratoNro { get; set; }

    public int? Interno { get; set; }

    public string? RazonSocial { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public string? Telefonos { get; set; }

    public string? Email { get; set; }

    public string? ActividadPrincipal { get; set; }

    public string? EstadoClave { get; set; }

    public int? FechaNacimiento { get; set; }

    public int? IdActividadPrincipal { get; set; }

    public double? IdPersona { get; set; }

    public double? NroDocumento { get; set; }

    public string? TipoClave { get; set; }

    public string? TipoDocumento { get; set; }

    public string? TipoPersona { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioCalle { get; set; }

    public int? CodLocalidadPostal { get; set; }
}
