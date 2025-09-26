using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSiniestrosWeb
{
    public int Interno { get; set; }

    public double? NroSiniestro { get; set; }

    public string? SiniestroCodigo { get; set; }

    public double? Poliza { get; set; }

    public double? Cuit { get; set; }

    public string? RazonSocial { get; set; }

    public int? Ciiu { get; set; }

    public string? Ciiudetalle { get; set; }

    public string? Establecimiento { get; set; }

    public string? EstablecimientoIdSrt { get; set; }

    public short? Tipos { get; set; }

    public int? EstablecimientoProvincia { get; set; }

    public string? EstProvDescr { get; set; }

    public string? EstablecimientoLocalidad { get; set; }

    public string? EstablecimientoLocalidadDescripcion { get; set; }

    public int? ProvinciaOcurrencia { get; set; }

    public string? ProvinciaOcurrenciaDes { get; set; }

    public string? LocalidadOcurrencia { get; set; }

    public string? LocalidadOcurrenciaDesc { get; set; }

    public int? Gestor { get; set; }

    public double? Cuil { get; set; }

    public string? ApellidoNombre { get; set; }

    public string? FechaNacimiento { get; set; }

    public int? Edad { get; set; }

    public string? ModalidadDenuncia { get; set; }

    public string? Tipo { get; set; }

    public string? Roam { get; set; }

    public string? Cronico { get; set; }

    public string? FechaOcurrencia { get; set; }

    public string? TomaConocimientoFecha { get; set; }

    public string? FechaDenuncia { get; set; }

    public string? Cie10 { get; set; }

    public string? DescripcionCie10 { get; set; }

    public string? FormaAccidente { get; set; }

    public string? NaturalezaLesion1 { get; set; }

    public string? NaturalezaLesion2 { get; set; }

    public string? NaturalezaLesion3 { get; set; }

    public string? AgenteMaterialAt { get; set; }

    public string? ZonaAfectadaAt { get; set; }

    public string? AgenteCausanteEp { get; set; }

    public string? AgenteMaterialEp { get; set; }

    public string? ZonaAfectadaEp { get; set; }

    public double? PrestadorActual { get; set; }

    public string? FechaAltaMedica { get; set; }

    public int? DiasIlt { get; set; }

    public int? ExpedienteCcmm { get; set; }

    public string? FechaDictamen { get; set; }

    public string? TipoIncapacidad { get; set; }

    public double? PorcentajeIncapacidad { get; set; }
}
