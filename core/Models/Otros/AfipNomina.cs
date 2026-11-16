using System;
using System.Collections.Generic;

namespace core.Models;

public partial class AfipNomina
{
    public int Interno { get; set; }

    public int? AfipArchivoInterno { get; set; }

    public int? AFIPArchivoNominasInterno { get; set; }

    public decimal? CuitContribuyente { get; set; }

    public int? Periodo { get; set; }

    public decimal? ObligacionNumero { get; set; }

    public short? ObligacionSecuencia { get; set; }

    public short? Banco { get; set; }

    public bool? CodigoRectificativa { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public decimal? CuitAportante { get; set; }

    public short? ModalidadContratacion { get; set; }

    public string? ZonaGeografica { get; set; }

    public short? Actividad { get; set; }

    public decimal? PorcentajeReduccion { get; set; }

    public decimal? RemuneracionTotal { get; set; }

    public decimal? RemuneracionImponible { get; set; }

    public decimal? PorcentajeAdicionalTareaRiesgosa { get; set; }

    public decimal? AporteObligatorioSS { get; set; }

    public decimal? AporteVoluntarioSS { get; set; }

    public int? CodigoART { get; set; }

    public DateTime? FechaProceso { get; set; }

    public byte? CondicionCuil { get; set; }

    public decimal? BaseImponibleAportes { get; set; }

    public byte? VersionAplicativo { get; set; }

    public byte? CodigoSiniestrado { get; set; }

    public byte? SituacionCuil { get; set; }

    public byte? Situacion1 { get; set; }

    public byte? Situacion1DiaDesde { get; set; }

    public byte? Situacion2 { get; set; }

    public byte? Situacion2DiaDesde { get; set; }

    public byte? Situacion3 { get; set; }

    public byte? Situacion3DiaDesde { get; set; }

    public decimal? Sueldo { get; set; }

    public decimal? SueldoAnualComplementario { get; set; }

    public decimal? ImporteHorasExtras { get; set; }

    public decimal? ImporteZonaDesfavorable { get; set; }

    public decimal? ImporteVacaciones { get; set; }

    public byte? CantidadDiasTrabajados { get; set; }

    public byte? ReleaseVersion { get; set; }

    public decimal? Adicionales { get; set; }

    public decimal? Premios { get; set; }

    public decimal? ConceptosNoRemunerativos { get; set; }
}

