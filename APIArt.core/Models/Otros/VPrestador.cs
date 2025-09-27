using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VPrestador
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public double? Codigo { get; set; }

    public double? CodigoReferencia { get; set; }

    public double? CodigoGerenciador { get; set; }

    public double? CodigoPrestador { get; set; }

    public double? CodigoEfector { get; set; }

    public int? TipoPrestador { get; set; }

    public string? Referente { get; set; }

    public double? CertificadoSss { get; set; }

    public int? CertificadoDesde { get; set; }

    public int? CertificadoHasta { get; set; }

    public int? ContratoInicio { get; set; }

    public int? ContratoCese { get; set; }

    public int? BajaFecha { get; set; }

    public int? BajaMotivo { get; set; }

    public byte? PrestadorCircunstancial { get; set; }

    public int? RInterno { get; set; }

    public double? RCuit { get; set; }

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
}
