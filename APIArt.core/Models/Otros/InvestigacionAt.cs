using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InvestigacionAt
{
    public int Interno { get; set; }

    public int? DenunciaInterno { get; set; }

    public int? Roamnumero { get; set; }

    public short? Roamanio { get; set; }

    public double? SiniestroNumero { get; set; }

    public int? DenunciaNumero { get; set; }

    public DateOnly? Realizada { get; set; }

    public string? Estado { get; set; }

    public double? TrabCuil { get; set; }

    public string? TrabApeNom { get; set; }

    public int? TrabNacimientoFecha { get; set; }

    public string? TrabSexo { get; set; }

    public short? TrabNacionalidad { get; set; }

    public string? TrabNacionalidadDescripcion { get; set; }

    public string? TrabDomicilioCalleNumero { get; set; }

    public string? TrabTelefono { get; set; }

    public string? TrabCpa { get; set; }

    public string? TrabCiudad { get; set; }

    public string? TrabProvinciaNombre { get; set; }

    public int? TrabProvinciaDgi { get; set; }

    public int? TrabProvinciaInterno { get; set; }

    public int? TrabPuestoActualCiuo88 { get; set; }

    public string? TrabPuestoActualDescripcion { get; set; }

    public string? TrabPuestoActualAntiguedadUnidad { get; set; }

    public int? TrabPuestoActualAntiguedadCantidad { get; set; }

    public int? TrabContratosTiposCodigo { get; set; }

    public double? EmplCuit { get; set; }

    public string? EmplRazonSocial { get; set; }

    public string? EmplDomicilioCalleNumero { get; set; }

    public string? EmplTelefono { get; set; }

    public string? EmplCpa { get; set; }

    public string? EmplCiudad { get; set; }

    public string? EmplProvinciaNombre { get; set; }

    public int? EmplProvinciaDgi { get; set; }

    public int? EmplProvinciaInterno { get; set; }

    public string? EmplGrupoFiscalizacionCodigo { get; set; }

    public string? EmplGrupoFiscalizacionDescripcion { get; set; }

    public byte? EmplGrupoFiscalizacionMuestra { get; set; }

    public int? EmplCiiu { get; set; }

    public int? EmplDotacion { get; set; }

    public double? OcurCuit { get; set; }

    public string? OcurRazonSocial { get; set; }

    public string? OcurDomicilioCalle { get; set; }

    public double? OcurDomicilioNro { get; set; }

    public string? OcurDomicilioPiso { get; set; }

    public string? OcurDomicilioDpto { get; set; }

    public string? OcurTelefono { get; set; }

    public string? OcurCpa { get; set; }

    public string? OcurCiudad { get; set; }

    public string? OcurProvinciaNombre { get; set; }

    public int? OcurProvinciaDgi { get; set; }

    public int? OcurProvinciaInterno { get; set; }

    public string? OcurGrupoFiscalizacionCodigo { get; set; }

    public string? OcurGrupoFiscalizacionDescripcion { get; set; }

    public byte? OcurGrupoFiscalizacionMuestra { get; set; }

    public string? OcurEstabTipo { get; set; }

    public int? OcurEstabNumero { get; set; }

    public int? OcurDotacion { get; set; }

    public int? OcurCiiu { get; set; }

    public int? OcurLugarTipo { get; set; }

    public string? OcurLugarDescripcion { get; set; }

    public DateOnly? OcurObraRecepcionAviso { get; set; }

    public DateOnly? OcurActividadInicioFecha { get; set; }

    public double? OcurSuperficie { get; set; }

    public int? OcurPlantas { get; set; }

    public int? OcurObrasTiposCodigo { get; set; }

    public int? OcurEmplActividadesDesarrollarCodigo { get; set; }

    public int? OcurObrasEtapasCodigo { get; set; }

    public byte? OcurProgramaSeguridadAprobado { get; set; }

    public int? OcurProgramaSeguridadEncuadre { get; set; }

    public DateOnly? OcurObraFinalizacion { get; set; }

    public DateOnly? OcurObraSuspencion { get; set; }

    public DateOnly? OcurObraReinicio { get; set; }

    public string? OcurOtrosDatos { get; set; }

    public int? AccDatZonaCuerpo { get; set; }

    public int? AccDatNaturalezaLesion { get; set; }

    public int? AccDatForma { get; set; }

    public string? AccDatAgenteCausante { get; set; }

    public DateTime? AccDatFechaHora { get; set; }

    public byte? AccDatTurnoHabitualRotativo { get; set; }

    public TimeOnly? AccDatTurnoHabitualDesde { get; set; }

    public TimeOnly? AccDatTurnoHabitualHasta { get; set; }

    public byte? AccDatRealizabaHorasExtra { get; set; }

    public string? AccDatTareasHabituales { get; set; }

    public string? AccDatTareasRealizaba { get; set; }

    public string? AccDatDescripcion { get; set; }

    public string? AccDatHechosNecesarios { get; set; }

    public string? Observaciones { get; set; }

    public string? RespApeNom { get; set; }

    public string? RespTitulo { get; set; }

    public string? RespMatriculaRuguNumero { get; set; }

    public string? RespMatriculaRuthNumero { get; set; }

    public string? RespMatriculaNumero { get; set; }

    public string? RespColegio { get; set; }

    public DateOnly? RespInvestigacion { get; set; }

    public string? OcurCodLocalidadSrt { get; set; }

    public string? OcurPartido { get; set; }

    public int? Tipo { get; set; }

    public DateOnly? InvestigacionAlerta { get; set; }

    public DateOnly? MedidaCorrectivaEjecucionFecha { get; set; }

    public DateOnly? MedidaCorrectivaVerificacionFecha { get; set; }

    public DateOnly? DenunciarAlerta { get; set; }

    public string? Mayor100Km { get; set; }

    public DateOnly? EntregaInformeFecha { get; set; }

    public DateOnly? InformarVisitaFallidaFecha { get; set; }

    public DateOnly? ReprogramarEntregaInformeFecha { get; set; }

    public DateOnly? VisitaControl6MesesCumplimientoFecha { get; set; }

    public DateOnly? VisitaControl6MesesCumplimientoAlerta { get; set; }

    public DateOnly? VisitaControl12MesesCumplimientoFecha { get; set; }

    public DateOnly? VisitaControl12MesesCumplimientoAlerta { get; set; }

    public DateOnly? NotificarExclusionFecha { get; set; }

    public DateTime? IngresoFechaHora { get; set; }

    public DateTime? UltimaModificacionFechaHora { get; set; }
}
