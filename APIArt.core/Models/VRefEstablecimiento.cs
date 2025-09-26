using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VRefEstablecimiento
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public short? NroSucursal { get; set; }

    public string? Nombre { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public int? Superficie { get; set; }

    public int? CantTrabajadores { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Codigo { get; set; }

    public int? Numero { get; set; }

    public short? Tipo { get; set; }

    public string? Descripcion { get; set; }

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }

    public byte? EsPrincipal { get; set; }

    public byte? EsTemporal { get; set; }

    public int? TipoOrganismo { get; set; }

    public int? Organismo { get; set; }

    public int? Ciiu { get; set; }

    public int? Ciiu2 { get; set; }

    public string? Cpa { get; set; }

    public int? Cp { get; set; }

    public int? FechaBaja { get; set; }

    public int? CodEstabEmpresa { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int? SrtlocalidadInterno { get; set; }

    public string? Vinculado { get; set; }

    public int? RefInterno { get; set; }

    public string? RefRazonSocial { get; set; }

    public string? RefCodLocalidadSrt { get; set; }

    public string? RefTelefonos { get; set; }

    public string? RefEmail { get; set; }

    public string? RefActividadPrincipal { get; set; }

    public string? RefEstadoClave { get; set; }

    public int? RefFechaNacimiento { get; set; }

    public int? RefIdActividadPrincipal { get; set; }

    public double? RefIdPersona { get; set; }

    public double? RefNroDocumento { get; set; }

    public string? RefTipoClave { get; set; }

    public string? RefTipoDocumento { get; set; }

    public string? RefTipoPersona { get; set; }

    public string? RefDomicilioEntreCalle2 { get; set; }

    public string? RefDomicilioEntreCalle1 { get; set; }

    public string? RefDomicilioDpto { get; set; }

    public string? RefDomicilioPiso { get; set; }

    public string? RefDomicilioNro { get; set; }

    public string? RefDomicilioCalle { get; set; }

    public int? RefCodLocalidadPostal { get; set; }
}
