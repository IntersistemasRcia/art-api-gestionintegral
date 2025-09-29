using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Models.FormulariosRGRL;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace APIArt.core.Models;

public partial class APIArtDbContext : DbContext
{
    public APIArtDbContext()
    {
    }

    public APIArtDbContext(DbContextOptions<APIArtDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {        
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }

    //public virtual DbSet<AfiTransferenciaDetalleDium> AfiTransferenciaDetalleDia { get; set; }

    //public virtual DbSet<AfiTransferenciaTotalDium> AfiTransferenciaTotalDia { get; set; }

    //public virtual DbSet<AfiliadoCuentaCorriente> AfiliadoCuentaCorrientes { get; set; }

    //public virtual DbSet<AfiliadoCuentaCorriente202311030928> AfiliadoCuentaCorriente202311030928s { get; set; }

    //public virtual DbSet<AfiliadoDato> AfiliadoDatos { get; set; }

    //public virtual DbSet<AfipArchivo> AfipArchivos { get; set; }

    //public virtual DbSet<AfipDeterminativa> AfipDeterminativas { get; set; }

    //public virtual DbSet<AfipDeterminativaAfiliadoCuentaCorriente202311030929> AfipDeterminativaAfiliadoCuentaCorriente202311030929s { get; set; }

    //public virtual DbSet<AfipDeterminativaOr> AfipDeterminativaOrs { get; set; }

    //public virtual DbSet<AfipTransferencia> AfipTransferencias { get; set; }

    //public virtual DbSet<AfipTransferenciasFecha> AfipTransferenciasFechas { get; set; }

    //public virtual DbSet<AfipTransferenciasFecha2> AfipTransferenciasFecha2s { get; set; }

    //public virtual DbSet<AfiprelacionesLaborale> AfiprelacionesLaborales { get; set; }

    //public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    //public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    //public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    //public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    //public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    //public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    //public virtual DbSet<AuditoriaArchivo> AuditoriaArchivos { get; set; }

    //public virtual DbSet<AuditoriaArchivosDetalle> AuditoriaArchivosDetalles { get; set; }

    //public virtual DbSet<AuditoriaDetalle> AuditoriaDetalles { get; set; }

    //public virtual DbSet<Auditorium> Auditoria { get; set; }

    //public virtual DbSet<AutDocumento> AutDocumentos { get; set; }

    //public virtual DbSet<AutDocumentoConexion> AutDocumentoConexions { get; set; }

    //public virtual DbSet<AutDocumentoSector> AutDocumentoSectors { get; set; }

    //public virtual DbSet<AutDocumentoTarea> AutDocumentoTareas { get; set; }

    //public virtual DbSet<AutParametro> AutParametros { get; set; }

    //public virtual DbSet<AutTarea> AutTareas { get; set; }

    //public virtual DbSet<Aux> Auxes { get; set; }

    //public virtual DbSet<AvisoObra> AvisoObras { get; set; }

    //public virtual DbSet<CantidadesAgrupadasCiiu> CantidadesAgrupadasCiius { get; set; }

    //public virtual DbSet<CantidadesEstablecimientosProvincium> CantidadesEstablecimientosProvincia { get; set; }

    //public virtual DbSet<CantidadesMontosPresupuestado> CantidadesMontosPresupuestados { get; set; }

    //public virtual DbSet<Capacitacione> Capacitaciones { get; set; }

    //public virtual DbSet<CapacitacionesEmpleador> CapacitacionesEmpleadors { get; set; }

    //public virtual DbSet<CapacitacionesPregunta> CapacitacionesPreguntas { get; set; }

    //public virtual DbSet<CapacitacionesUsuario> CapacitacionesUsuarios { get; set; }

    //public virtual DbSet<Ccmmcaso> Ccmmcasos { get; set; }

    //public virtual DbSet<CcmmcasosAdjunto> CcmmcasosAdjuntos { get; set; }

    //public virtual DbSet<CcmmcasosCaratulaExpediente> CcmmcasosCaratulaExpedientes { get; set; }

    //public virtual DbSet<CcmmcasosTipoDeterminacionIncapacidad> CcmmcasosTipoDeterminacionIncapacidads { get; set; }

    //public virtual DbSet<CcmmcasosTipoValoracionDanio> CcmmcasosTipoValoracionDanios { get; set; }

    //public virtual DbSet<Conciliadore> Conciliadores { get; set; }

    //public virtual DbSet<Consulta20220802> Consulta20220802s { get; set; }

    //public virtual DbSet<Consulta202208022> Consulta202208022s { get; set; }

    //public virtual DbSet<CtaCtePago> CtaCtePagos { get; set; }

    //public virtual DbSet<CtaCteRetencione> CtaCteRetenciones { get; set; }

    //public virtual DbSet<CtaCteTiposPago> CtaCteTiposPagos { get; set; }

    //public virtual DbSet<CtaCteTiposRetencion> CtaCteTiposRetencions { get; set; }

    public virtual DbSet<Cuestionario> Cuestionarios { get; set; }

    //public virtual DbSet<DemandasJudiciale> DemandasJudiciales { get; set; }

    //public virtual DbSet<DemandasJudicialesActuacionesJudiciale> DemandasJudicialesActuacionesJudiciales { get; set; }

    //public virtual DbSet<DemandasJudicialesActuacionesProfesionale> DemandasJudicialesActuacionesProfesionales { get; set; }

    //public virtual DbSet<DemandasJudicialesConciliacion> DemandasJudicialesConciliacions { get; set; }

    //public virtual DbSet<DenunciaInstanciaAuditorium> DenunciaInstanciaAuditoria { get; set; }

    //public virtual DbSet<DenunciaInstanciaImagene> DenunciaInstanciaImagenes { get; set; }

    //public virtual DbSet<DenunciaInstanciaReingreso> DenunciaInstanciaReingresos { get; set; }

    //public virtual DbSet<DenunciaInstanciaReintegro> DenunciaInstanciaReintegros { get; set; }

    //public virtual DbSet<DenunciaInstanciaReintegroDetalle> DenunciaInstanciaReintegroDetalles { get; set; }

    //public virtual DbSet<DenunciaInstancium> DenunciaInstancia { get; set; }

    //public virtual DbSet<DenunciaSiniestro> DenunciaSiniestros { get; set; }

    //public virtual DbSet<DenunciaSiniestroPractica> DenunciaSiniestroPracticas { get; set; }

    //public virtual DbSet<Denuncium> Denuncia { get; set; }

    //public virtual DbSet<DinerariaCabecera> DinerariaCabeceras { get; set; }

    //public virtual DbSet<DinerariaNovedad> DinerariaNovedads { get; set; }

    //public virtual DbSet<EmpleadorCuentaCorriente> EmpleadorCuentaCorrientes { get; set; }

    //public virtual DbSet<EmpleadorCuentaCorriente2> EmpleadorCuentaCorriente2s { get; set; }

    //public virtual DbSet<EmpleadorCuentaCorrienteCompletum> EmpleadorCuentaCorrienteCompleta { get; set; }

    //public virtual DbSet<EmpleadorCuentaCorrientePresuntum> EmpleadorCuentaCorrientePresunta { get; set; }

    //public virtual DbSet<EmpleadorTrabajadore> EmpleadorTrabajadores { get; set; }

    //public virtual DbSet<EnfermedadReclamadum> EnfermedadReclamada { get; set; }

    //public virtual DbSet<ExamenesPeriodico> ExamenesPeriodicos { get; set; }

    //public virtual DbSet<ExamenesPeriodicosTrabajadore> ExamenesPeriodicosTrabajadores { get; set; }

    //public virtual DbSet<ExamenesPeriodicosTrabajadoresAdjunto> ExamenesPeriodicosTrabajadoresAdjuntos { get; set; }

    //public virtual DbSet<ExamenesPeriodicosTrabajadoresExamene> ExamenesPeriodicosTrabajadoresExamenes { get; set; }

    public virtual DbSet<Formulario> Formularios { get; set; }

    //public virtual DbSet<Formularios2> Formularios2s { get; set; }

    public virtual DbSet<FormularioRAR> FormulariosRAR { get; set; }

    public virtual DbSet<FormularioRARDetalle> FormulariosRARDetalle { get; set; }

    //public virtual DbSet<FormulariosRardetalleAgente> FormulariosRardetalleAgentes { get; set; }

    //public virtual DbSet<GestionCabecera> GestionCabeceras { get; set; }

    //public virtual DbSet<GestionMovimiento> GestionMovimientos { get; set; }

    //public virtual DbSet<GestionMovimientoImagen> GestionMovimientoImagens { get; set; }

    //public virtual DbSet<GregarTrabajadore> GregarTrabajadores { get; set; }

    //public virtual DbSet<InteresesEmpleadoresVencimiento> InteresesEmpleadoresVencimientos { get; set; }

    //public virtual DbSet<InvestigacionAt> InvestigacionAts { get; set; }

    //public virtual DbSet<InvestigacionAtcausa> InvestigacionAtcausas { get; set; }

    //public virtual DbSet<InvestigacionAtcomplementario> InvestigacionAtcomplementarios { get; set; }

    //public virtual DbSet<InvestigacionAtentrevista> InvestigacionAtentrevistas { get; set; }

    //public virtual DbSet<InvestigacionAtmedida> InvestigacionAtmedidas { get; set; }

    //public virtual DbSet<InvestigacionAtsegimiento> InvestigacionAtsegimientos { get; set; }

    //public virtual DbSet<Juzgado> Juzgados { get; set; }

    //public virtual DbSet<Modulo> Modulos { get; set; }

    //public virtual DbSet<Notificacione> Notificaciones { get; set; }

    //public virtual DbSet<ObjetoReclamo> ObjetoReclamos { get; set; }

    //public virtual DbSet<Pesecaratula> Pesecaratulas { get; set; }

    //public virtual DbSet<PesedenunciasIncumplimiento> PesedenunciasIncumplimientos { get; set; }

    //public virtual DbSet<Peseigeestablecimiento> Peseigeestablecimientos { get; set; }

    //public virtual DbSet<PeseinformeGeneralEmpleador> PeseinformeGeneralEmpleadors { get; set; }

    //public virtual DbSet<PeseplanReduccionSiniestralidad> PeseplanReduccionSiniestralidads { get; set; }

    //public virtual DbSet<PeseplanVisita> PeseplanVisitas { get; set; }

    //public virtual DbSet<PeseseguimientoPr> PeseseguimientoPrs { get; set; }

    //public virtual DbSet<PolizaCabecera> PolizaCabeceras { get; set; }

    //public virtual DbSet<PolizaDato> PolizaDatos { get; set; }

    //public virtual DbSet<PosiblesVisita> PosiblesVisitas { get; set; }

    //public virtual DbSet<Pregunta> Preguntas { get; set; }

    public virtual DbSet<Presentacion> Presentaciones { get; set; }

    //public virtual DbSet<ProvCajaMovimiento> ProvCajaMovimientos { get; set; }

    //public virtual DbSet<ProvCajaProceso> ProvCajaProcesos { get; set; }

    //public virtual DbSet<ProvCajaProcesoPago> ProvCajaProcesoPagos { get; set; }

    //public virtual DbSet<ProvComprobante> ProvComprobantes { get; set; }

    //public virtual DbSet<ProvComprobanteDetalle> ProvComprobanteDetalles { get; set; }

    //public virtual DbSet<ProvComprobatePorProvOrdenPago> ProvComprobatePorProvOrdenPagos { get; set; }

    //public virtual DbSet<ProvCtaCteEntidadFinanciera> ProvCtaCteEntidadFinancieras { get; set; }

    //public virtual DbSet<ProvCtaCteProveedor> ProvCtaCteProveedors { get; set; }

    //public virtual DbSet<ProvOrdenPago> ProvOrdenPagos { get; set; }

    //public virtual DbSet<ProvOrdenPagoDetalle> ProvOrdenPagoDetalles { get; set; }

    //public virtual DbSet<ProvRetencione> ProvRetenciones { get; set; }

    //public virtual DbSet<ProveedorCuentaCorriente> ProveedorCuentaCorrientes { get; set; }

    //public virtual DbSet<ReclamoConsultaContacto> ReclamoConsultaContactos { get; set; }

    //public virtual DbSet<ReclamoConsultaContactoDomicilio> ReclamoConsultaContactoDomicilios { get; set; }

    //public virtual DbSet<ReclamoConsultaDetalle> ReclamoConsultaDetalles { get; set; }

    //public virtual DbSet<ReclamoConsultaMedio> ReclamoConsultaMedios { get; set; }

    //public virtual DbSet<ReclamoConsultaResponder> ReclamoConsultaResponders { get; set; }

    //public virtual DbSet<ReclamoConsultum> ReclamoConsulta { get; set; }

    public virtual DbSet<RefAgenteCausante> RefAgenteCausante { get; set; }

    public virtual DbSet<RefAgenteMaterialAsociado> RefAgenteMaterialAsociado { get; set; }

    //public virtual DbSet<RefCcmmadjuntosTipo> RefCcmmadjuntosTipos { get; set; }

    //public virtual DbSet<RefCcmmmotivo> RefCcmmmotivos { get; set; }

    //public virtual DbSet<RefCcmmtipo> RefCcmmtipos { get; set; }

    //public virtual DbSet<RefCiiu> RefCiius { get; set; }

    //public virtual DbSet<RefCiiu2> RefCiiu2s { get; set; }

    //public virtual DbSet<RefCiiu4> RefCiiu4s { get; set; }

    //public virtual DbSet<RefCiiuunDigito> RefCiiuunDigitos { get; set; }

    //public virtual DbSet<RefContratosTipo> RefContratosTipos { get; set; }

    //public virtual DbSet<RefCronogramaVisita> RefCronogramaVisitas { get; set; }

    //public virtual DbSet<RefDenunciaImagenTipo> RefDenunciaImagenTipos { get; set; }

    //public virtual DbSet<RefDenunciaNotificacionTipo> RefDenunciaNotificacionTipos { get; set; }

    //public virtual DbSet<RefDepartamento> RefDepartamentos { get; set; }

    //public virtual DbSet<RefDiagnostico> RefDiagnosticos { get; set; }

    //public virtual DbSet<RefEmpleador> RefEmpleadors { get; set; }

    //public virtual DbSet<RefEmpleadorRegimene> RefEmpleadorRegimenes { get; set; }

    //public virtual DbSet<RefEspecialidad> RefEspecialidads { get; set; }

    //public virtual DbSet<RefEspecialidad202411201254> RefEspecialidad202411201254s { get; set; }

    public virtual DbSet<RefEstablecimiento> RefEstablecimiento { get; set; }

    //public virtual DbSet<RefEstadoCivil> RefEstadoCivils { get; set; }

    //public virtual DbSet<RefEvolucionFfep> RefEvolucionFfeps { get; set; }

    //public virtual DbSet<RefExamenesPeriodicosTipo> RefExamenesPeriodicosTipos { get; set; }

    //public virtual DbSet<RefInvAtagenteCausante> RefInvAtagenteCausantes { get; set; }

    //public virtual DbSet<RefInvAtformaAccidente> RefInvAtformaAccidentes { get; set; }

    //public virtual DbSet<RefInvAtnaturalezaLesion> RefInvAtnaturalezaLesions { get; set; }

    //public virtual DbSet<RefInvAtzonaCuerpoAfectadum> RefInvAtzonaCuerpoAfectada { get; set; }

    //public virtual DbSet<RefLocalidad> RefLocalidads { get; set; }

    //public virtual DbSet<RefLocalidad2> RefLocalidad2s { get; set; }

    //public virtual DbSet<RefNaturalezaLesion> RefNaturalezaLesions { get; set; }

    //public virtual DbSet<RefNomenclador> RefNomencladors { get; set; }

    //public virtual DbSet<RefNomenclador2> RefNomenclador2s { get; set; }

    //public virtual DbSet<RefNominaTrabajadore> RefNominaTrabajadores { get; set; }

    //public virtual DbSet<RefObraSocial> RefObraSocials { get; set; }

    //public virtual DbSet<RefObrasTipo> RefObrasTipos { get; set; }

    //public virtual DbSet<RefPai> RefPais { get; set; }

    //public virtual DbSet<RefPrestador> RefPrestadors { get; set; }

    //public virtual DbSet<RefPrestador202203171719> RefPrestador202203171719s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidad> RefPrestadorEspecialidads { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno118> RefPrestadorEspecialidadPrestadorInterno118s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno119> RefPrestadorEspecialidadPrestadorInterno119s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno163> RefPrestadorEspecialidadPrestadorInterno163s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno39> RefPrestadorEspecialidadPrestadorInterno39s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno90> RefPrestadorEspecialidadPrestadorInterno90s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno92> RefPrestadorEspecialidadPrestadorInterno92s { get; set; }

    //public virtual DbSet<RefPrestadorEspecialidadPrestadorInterno98> RefPrestadorEspecialidadPrestadorInterno98s { get; set; }

    //public virtual DbSet<RefPrestadorLocacion> RefPrestadorLocacions { get; set; }

    //public virtual DbSet<RefPreventor> RefPreventors { get; set; }

    //public virtual DbSet<RefPreventorCapitadora> RefPreventorCapitadoras { get; set; }

    //public virtual DbSet<RefPreventorZona> RefPreventorZonas { get; set; }

    //public virtual DbSet<RefProvCaja> RefProvCajas { get; set; }

    //public virtual DbSet<RefProvConcepto> RefProvConceptos { get; set; }

    //public virtual DbSet<RefProvEntidadFinanciera> RefProvEntidadFinancieras { get; set; }

    //public virtual DbSet<RefProvFormaPago> RefProvFormaPagos { get; set; }

    //public virtual DbSet<RefProvMonedum> RefProvMoneda { get; set; }

    //public virtual DbSet<RefProvMovimientosTipo> RefProvMovimientosTipos { get; set; }

    //public virtual DbSet<RefProvSituacionIva> RefProvSituacionIvas { get; set; }

    //public virtual DbSet<RefProvTiposRetencion> RefProvTiposRetencions { get; set; }

    //public virtual DbSet<RefProveedor> RefProveedors { get; set; }

    //public virtual DbSet<RefProveedorRubro> RefProveedorRubros { get; set; }

    //public virtual DbSet<RefProveedorRubroTipo> RefProveedorRubroTipos { get; set; }

    //public virtual DbSet<RefProvinciaDepartamento> RefProvinciaDepartamentos { get; set; }

    //public virtual DbSet<RefReclamoConsultaOrigen> RefReclamoConsultaOrigens { get; set; }

    //public virtual DbSet<RefReclamoConsultaSector> RefReclamoConsultaSectors { get; set; }

    //public virtual DbSet<RefReclamoConsultaTema> RefReclamoConsultaTemas { get; set; }

    //public virtual DbSet<RefReclamoConsultaTemaCategorium> RefReclamoConsultaTemaCategoria { get; set; }

    //public virtual DbSet<RefReclamoConsultaTemaSector> RefReclamoConsultaTemaSectors { get; set; }

    //public virtual DbSet<RefReclamoConsultaTipoTramite> RefReclamoConsultaTipoTramites { get; set; }

    //public virtual DbSet<RefRelacionesLaboralesMovimiento> RefRelacionesLaboralesMovimientos { get; set; }

    //public virtual DbSet<RefRelacionesLaboralesSituacionesBaja> RefRelacionesLaboralesSituacionesBajas { get; set; }

    //public virtual DbSet<RefRoam> RefRoams { get; set; }

    //public virtual DbSet<RefSector> RefSectors { get; set; }

    //public virtual DbSet<RefSvccmetodosDosimetrium> RefSvccmetodosDosimetria { get; set; }

    //public virtual DbSet<RefSvcctiposDosimetrium> RefSvcctiposDosimetria { get; set; }

    //public virtual DbSet<RefVisitasIncumplimientosMotivo> RefVisitasIncumplimientosMotivos { get; set; }

    //public virtual DbSet<RefZonaCuerpoAfectadum> RefZonaCuerpoAfectada { get; set; }

    //public virtual DbSet<RefZonaPreventor> RefZonaPreventors { get; set; }

    public virtual DbSet<ReferenteDato> ReferenteDatos { get; set; }

    //public virtual DbSet<ReferenteDomicilio> ReferenteDomicilios { get; set; }

    //public virtual DbSet<RelacionesLaborale> RelacionesLaborales { get; set; }

    public virtual DbSet<RespuestaContratista> RespuestasContratista { get; set; }

    public virtual DbSet<RespuestaCuestionario> RespuestasCuestionario { get; set; }

    public virtual DbSet<RespuestaFormulario> RespuestasFormulario { get; set; }

    public virtual DbSet<RespuestasFormularioRel> RespuestasFormularioRel { get; set; }

    public virtual DbSet<RespuestaGremio> RespuestasGremio { get; set; }

    public virtual DbSet<RespuestaResponsable> RespuestasResponsable { get; set; }

    public virtual DbSet<Seccion> Secciones { get; set; }

    //public virtual DbSet<Sistema> Sistemas { get; set; }

    //public virtual DbSet<Srtaseguradora> Srtaseguradoras { get; set; }

    //public virtual DbSet<SrtaseguradorasArea> SrtaseguradorasAreas { get; set; }

    //public virtual DbSet<Srtcesione> Srtcesiones { get; set; }

    //public virtual DbSet<SrtcnoEstado> SrtcnoEstados { get; set; }

    //public virtual DbSet<Srtcomercializador> Srtcomercializadors { get; set; }

    //public virtual DbSet<SrtcomercializadorAdicionalPoliza> SrtcomercializadorAdicionalPolizas { get; set; }

    //public virtual DbSet<SrtcomisionesMedica> SrtcomisionesMedicas { get; set; }

    //public virtual DbSet<SrtcronicosEstado> SrtcronicosEstados { get; set; }

    //public virtual DbSet<SrtcronicosIncapacidade> SrtcronicosIncapacidades { get; set; }

    //public virtual DbSet<SrtcronicosRecalificacione> SrtcronicosRecalificaciones { get; set; }

    //public virtual DbSet<SrtcronicosTiposPeriodicidad> SrtcronicosTiposPeriodicidads { get; set; }

    //public virtual DbSet<SrtcronicosTraslado> SrtcronicosTraslados { get; set; }

    //public virtual DbSet<SrtcuitesAsociado> SrtcuitesAsociados { get; set; }

    //public virtual DbSet<SrtentidadProperty> SrtentidadProperties { get; set; }

    //public virtual DbSet<Srtenvio> Srtenvios { get; set; }

    //public virtual DbSet<SrtenviosProgramacionAnualPrevencion> SrtenviosProgramacionAnualPrevencions { get; set; }

    //public virtual DbSet<SrtenviosProgramacionAnualPrevencionDetalle> SrtenviosProgramacionAnualPrevencionDetalles { get; set; }

    //public virtual DbSet<SrtenviosRgrl> SrtenviosRgrls { get; set; }

    //public virtual DbSet<SrtenviosRgrlrespuesta> SrtenviosRgrlrespuestas { get; set; }

    //public virtual DbSet<SrtenviosSiniestro> SrtenviosSiniestros { get; set; }

    //public virtual DbSet<SrtenviosVisita> SrtenviosVisitas { get; set; }

    //public virtual DbSet<SrtenviosVisitasDetalle> SrtenviosVisitasDetalles { get; set; }

    //public virtual DbSet<SrtenviosVisitasDetalleFix030302> SrtenviosVisitasDetalleFix030302s { get; set; }

    //public virtual DbSet<SrteserviciosSector> SrteserviciosSectors { get; set; }

    //public virtual DbSet<SrteserviciosTipo> SrteserviciosTipos { get; set; }

    //public virtual DbSet<SrtestablecimientoTiposEstablecimiento> SrtestablecimientoTiposEstablecimientos { get; set; }

    //public virtual DbSet<SrtexpDiagnostico> SrtexpDiagnosticos { get; set; }

    //public virtual DbSet<SrtexpedientesMotivo> SrtexpedientesMotivos { get; set; }

    //public virtual DbSet<SrtfirmantePoliza> SrtfirmantePolizas { get; set; }

    //public virtual DbSet<SrthospitalesPublico> SrthospitalesPublicos { get; set; }

    //public virtual DbSet<SrtindicesRipte> SrtindicesRiptes { get; set; }

    public virtual DbSet<SRTLocalidad> Srtlocalidad { get; set; }

    //public virtual DbSet<SrtlocalidadCodPostal> SrtlocalidadCodPostals { get; set; }

    //public virtual DbSet<Srtlocalidade> Srtlocalidades { get; set; }

    //public virtual DbSet<SrtloteAvisoObra> SrtloteAvisoObras { get; set; }

    //public virtual DbSet<SrtloteDemandasJudiciale> SrtloteDemandasJudiciales { get; set; }

    //public virtual DbSet<SrtloteInvestigacionAt> SrtloteInvestigacionAts { get; set; }

    //public virtual DbSet<SrtlotePese> SrtlotePeses { get; set; }

    //public virtual DbSet<SrtloteVisita> SrtloteVisitas { get; set; }

    //public virtual DbSet<SrtloteVisitasFix030302> SrtloteVisitasFix030302s { get; set; }

    //public virtual DbSet<SrtlotesSiniestro> SrtlotesSiniestros { get; set; }

    //public virtual DbSet<SrtmotivosBaja> SrtmotivosBajas { get; set; }

    //public virtual DbSet<SrtmudenunciasTiposCodigosMotivo> SrtmudenunciasTiposCodigosMotivos { get; set; }

    //public virtual DbSet<SrtmudenunciasTmotivosBaja> SrtmudenunciasTmotivosBajas { get; set; }

    //public virtual DbSet<SrtmuprogramasMuestra> SrtmuprogramasMuestras { get; set; }

    //public virtual DbSet<SrtmuresultadoVisita> SrtmuresultadoVisitas { get; set; }

    //public virtual DbSet<SrtmutipoPrograma> SrtmutipoProgramas { get; set; }

    //public virtual DbSet<SrtmutiposEstado> SrtmutiposEstados { get; set; }

    //public virtual DbSet<SrtmutiposObra> SrtmutiposObras { get; set; }

    //public virtual DbSet<SrtmutiposResultado> SrtmutiposResultados { get; set; }

    //public virtual DbSet<SrtmutiposVisita> SrtmutiposVisitas { get; set; }

    //public virtual DbSet<SrtmuvisitasTmotivosBaja> SrtmuvisitasTmotivosBajas { get; set; }

    //public virtual DbSet<SrtoperacionesContrato> SrtoperacionesContratos { get; set; }

    //public virtual DbSet<Srtpdestado> Srtpdestados { get; set; }

    //public virtual DbSet<SrtpdmotivoSorteo> SrtpdmotivoSorteos { get; set; }

    //public virtual DbSet<Srtpdmovimiento> Srtpdmovimientos { get; set; }

    //public virtual DbSet<Srtpdoperacion> Srtpdoperacions { get; set; }

    //public virtual DbSet<Srtpoliza> Srtpolizas { get; set; }

    //public virtual DbSet<SrtpolizaMovimiento> SrtpolizaMovimientos { get; set; }

    //public virtual DbSet<SrtprestacionesDinerariasEstado> SrtprestacionesDinerariasEstados { get; set; }

    //public virtual DbSet<SrtprestacionesDinerariasMotivosBaja> SrtprestacionesDinerariasMotivosBajas { get; set; }

    //public virtual DbSet<SrtprestacionesDinerariasOrgInterviniente> SrtprestacionesDinerariasOrgIntervinientes { get; set; }

    //public virtual DbSet<SrtprestacionesDinerariasSisResponsabilidade> SrtprestacionesDinerariasSisResponsabilidades { get; set; }

    //public virtual DbSet<SrtprestacionesDinerariasTiposPrestacione> SrtprestacionesDinerariasTiposPrestaciones { get; set; }

    //public virtual DbSet<Srtprovincia> Srtprovincias { get; set; }

    //public virtual DbSet<SrtpublicacionesCiiu> SrtpublicacionesCiius { get; set; }

    //public virtual DbSet<SrtpublicacionesCiiuconversion> SrtpublicacionesCiiuconversions { get; set; }

    //public virtual DbSet<SrtrecReferencia> SrtrecReferencias { get; set; }

    //public virtual DbSet<SrtregistroPrestadorTmotivosBaja> SrtregistroPrestadorTmotivosBajas { get; set; }

    //public virtual DbSet<SrtregistroPrestadorTprestadore> SrtregistroPrestadorTprestadores { get; set; }

    //public virtual DbSet<SrtregistroPrestadorTservicio> SrtregistroPrestadorTservicios { get; set; }

    //public virtual DbSet<SrtregistroPrestadorTservicios202411191554> SrtregistroPrestadorTservicios202411191554s { get; set; }

    //public virtual DbSet<SrtsiniestralidadAgenteCausante> SrtsiniestralidadAgenteCausantes { get; set; }

    //public virtual DbSet<SrtsiniestralidadAgenteMaterialAsociado> SrtsiniestralidadAgenteMaterialAsociados { get; set; }

    //public virtual DbSet<SrtsiniestralidadCiuo88> SrtsiniestralidadCiuo88s { get; set; }

    //public virtual DbSet<SrtsiniestralidadCodigoSiniestro> SrtsiniestralidadCodigoSiniestros { get; set; }

    //public virtual DbSet<SrtsiniestralidadDiagnostico> SrtsiniestralidadDiagnosticos { get; set; }

    //public virtual DbSet<SrtsiniestralidadEgreso> SrtsiniestralidadEgresos { get; set; }

    //public virtual DbSet<SrtsiniestralidadFormaAccidente> SrtsiniestralidadFormaAccidentes { get; set; }

    //public virtual DbSet<SrtsiniestralidadGradoIncapacidad> SrtsiniestralidadGradoIncapacidads { get; set; }

    //public virtual DbSet<SrtsiniestralidadLesion> SrtsiniestralidadLesions { get; set; }

    //public virtual DbSet<SrtsiniestralidadMotivoCeseipp> SrtsiniestralidadMotivoCeseipps { get; set; }

    //public virtual DbSet<SrtsiniestralidadTipoContingencium> SrtsiniestralidadTipoContingencia { get; set; }

    //public virtual DbSet<SrtsiniestralidadTipoSiniestro> SrtsiniestralidadTipoSiniestros { get; set; }

    //public virtual DbSet<SrtsiniestralidadZonaCuerpo> SrtsiniestralidadZonaCuerpos { get; set; }

    //public virtual DbSet<Srtspdestado> Srtspdestados { get; set; }

    //public virtual DbSet<SrtsvccexamenMedico> SrtsvccexamenMedicos { get; set; }

    //public virtual DbSet<SrtsvcctcaracteristicasEquipo> SrtsvcctcaracteristicasEquipos { get; set; }

    //public virtual DbSet<Srtsvcctcontratacion> Srtsvcctcontratacions { get; set; }

    //public virtual DbSet<SrtsvcctelementosProteccionPersonal> SrtsvcctelementosProteccionPersonals { get; set; }

    //public virtual DbSet<Srtsvcctfrecuencium> Srtsvcctfrecuencia { get; set; }

    //public virtual DbSet<SrtsvcctmedidasPreventiva> SrtsvcctmedidasPreventivas { get; set; }

    //public virtual DbSet<SrtsvcctmetodosProcesadosImagene> SrtsvcctmetodosProcesadosImagenes { get; set; }

    //public virtual DbSet<SrtsvcctmodoEmpleo> SrtsvcctmodoEmpleos { get; set; }

    //public virtual DbSet<SrtsvcctmotivosPresentacione> SrtsvcctmotivosPresentaciones { get; set; }

    //public virtual DbSet<Srtsvcctrepresentacion> Srtsvcctrepresentacions { get; set; }

    //public virtual DbSet<Srtsvcctsustancia> Srtsvcctsustancias { get; set; }

    //public virtual DbSet<SrtsvccttipoProfesionalResponsable> SrtsvccttipoProfesionalResponsables { get; set; }

    //public virtual DbSet<SrtsvccttiposEquipo> SrtsvccttiposEquipos { get; set; }

    //public virtual DbSet<SrtsvccttiposFuentesEquipo> SrtsvccttiposFuentesEquipos { get; set; }

    //public virtual DbSet<SrtsvccttiposRadiacione> SrtsvccttiposRadiaciones { get; set; }

    //public virtual DbSet<SrtsvcctunidadesMedida> SrtsvcctunidadesMedidas { get; set; }

    //public virtual DbSet<SrtsvcctusoOrigen> SrtsvcctusoOrigens { get; set; }

    //public virtual DbSet<SrttasasBna> SrttasasBnas { get; set; }

    //public virtual DbSet<SrttiposDocumento> SrttiposDocumentos { get; set; }

    //public virtual DbSet<SrttiposOrganismo> SrttiposOrganismos { get; set; }

    //public virtual DbSet<SrtventanillaArtestado> SrtventanillaArtestados { get; set; }

    //public virtual DbSet<SrtventanillaArttipoRequerimiento> SrtventanillaArttipoRequerimientos { get; set; }

    //public virtual DbSet<Ssnafectacione> Ssnafectaciones { get; set; }

    //public virtual DbSet<Ssnaseguradora> Ssnaseguradoras { get; set; }

    //public virtual DbSet<SsnbalanceCuenta> SsnbalanceCuentas { get; set; }

    //public virtual DbSet<Ssnbanco> Ssnbancos { get; set; }

    //public virtual DbSet<SsnbienesDeUsoDef> SsnbienesDeUsoDefs { get; set; }

    //public virtual DbSet<SsnbienesUso> SsnbienesUsos { get; set; }

    //public virtual DbSet<SsncapitalesMinimo> SsncapitalesMinimos { get; set; }

    //public virtual DbSet<SsnconceptosEepn> SsnconceptosEepns { get; set; }

    //public virtual DbSet<SsnconceptosFfep> SsnconceptosFfeps { get; set; }

    //public virtual DbSet<SsncuentasPasivosMonExt> SsncuentasPasivosMonExts { get; set; }

    //public virtual DbSet<Ssndisponibilidade> Ssndisponibilidades { get; set; }

    //public virtual DbSet<SsnenvioBalanceCuenta> SsnenvioBalanceCuentas { get; set; }

    //public virtual DbSet<SsnenvioBienesUso> SsnenvioBienesUsos { get; set; }

    //public virtual DbSet<SsnenvioDisponibilidade> SsnenvioDisponibilidades { get; set; }

    //public virtual DbSet<SsnenvioEstadoCapitalesMinimo> SsnenvioEstadoCapitalesMinimos { get; set; }

    //public virtual DbSet<SsnenvioEstadoCober> SsnenvioEstadoCobers { get; set; }

    //public virtual DbSet<SsnenvioEstadoCoberInvExc> SsnenvioEstadoCoberInvExcs { get; set; }

    //public virtual DbSet<SsnenvioEstadoCoberOtrosMasLoc> SsnenvioEstadoCoberOtrosMasLocs { get; set; }

    //public virtual DbSet<SsnenvioEstadoCoberOtrosMenosDeudasYct> SsnenvioEstadoCoberOtrosMenosDeudasYcts { get; set; }

    //public virtual DbSet<SsnenvioEstadoCoberOtrosMenosLoc> SsnenvioEstadoCoberOtrosMenosLocs { get; set; }

    //public virtual DbSet<SsnenvioEstadoCoberPfexc> SsnenvioEstadoCoberPfexcs { get; set; }

    //public virtual DbSet<SsnenvioEstadoFlujoEfectivo> SsnenvioEstadoFlujoEfectivos { get; set; }

    //public virtual DbSet<SsnenvioEvolucionPn> SsnenvioEvolucionPns { get; set; }

    //public virtual DbSet<SsnenvioFinanciera> SsnenvioFinancieras { get; set; }

    //public virtual DbSet<SsnenvioFondoFiduciarioEnfermedadesProfesionale> SsnenvioFondoFiduciarioEnfermedadesProfesionales { get; set; }

    //public virtual DbSet<SsnenvioInmueble> SsnenvioInmuebles { get; set; }

    //public virtual DbSet<SsnenvioInversion> SsnenvioInversions { get; set; }

    //public virtual DbSet<SsnenvioInversionCanje> SsnenvioInversionCanjes { get; set; }

    //public virtual DbSet<SsnenvioInversionCompra> SsnenvioInversionCompras { get; set; }

    //public virtual DbSet<SsnenvioInversionPlazoFijo> SsnenvioInversionPlazoFijos { get; set; }

    //public virtual DbSet<SsnenvioInversionPlazoFijo20250805> SsnenvioInversionPlazoFijo20250805s { get; set; }

    //public virtual DbSet<SsnenvioInversionStockCheque> SsnenvioInversionStockCheques { get; set; }

    //public virtual DbSet<SsnenvioInversionStockCheque202507040858> SsnenvioInversionStockCheque202507040858s { get; set; }

    //public virtual DbSet<SsnenvioInversionStockCheque20250805> SsnenvioInversionStockCheque20250805s { get; set; }

    //public virtual DbSet<SsnenvioInversionStockInversion> SsnenvioInversionStockInversions { get; set; }

    //public virtual DbSet<SsnenvioInversionStockInversion202507040858> SsnenvioInversionStockInversion202507040858s { get; set; }

    //public virtual DbSet<SsnenvioInversionStockInversion20250805> SsnenvioInversionStockInversion20250805s { get; set; }

    //public virtual DbSet<SsnenvioInversionStockPlazoFijo> SsnenvioInversionStockPlazoFijos { get; set; }

    //public virtual DbSet<SsnenvioInversionStockPlazoFijo202507040858> SsnenvioInversionStockPlazoFijo202507040858s { get; set; }

    //public virtual DbSet<SsnenvioInversionStockPlazoFijo20250805> SsnenvioInversionStockPlazoFijo20250805s { get; set; }

    //public virtual DbSet<SsnenvioInversionVentum> SsnenvioInversionVenta { get; set; }

    //public virtual DbSet<SsnenvioMontoSiniestrosArt> SsnenvioMontoSiniestrosArts { get; set; }

    //public virtual DbSet<SsnenvioOtrasInversione> SsnenvioOtrasInversiones { get; set; }

    //public virtual DbSet<SsnenvioOtrosActivo> SsnenvioOtrosActivos { get; set; }

    //public virtual DbSet<SsnenvioOtrosCreditosDeudoresVario> SsnenvioOtrosCreditosDeudoresVarios { get; set; }

    //public virtual DbSet<SsnenvioOtrosCreditosPrevIncobrabilidad> SsnenvioOtrosCreditosPrevIncobrabilidads { get; set; }

    //public virtual DbSet<SsnenvioOtrosCreditosPsp> SsnenvioOtrosCreditosPsps { get; set; }

    //public virtual DbSet<SsnenvioPasivoGlobalArt> SsnenvioPasivoGlobalArts { get; set; }

    //public virtual DbSet<SsnenvioPasivoReclamacionesJudicialesArt> SsnenvioPasivoReclamacionesJudicialesArts { get; set; }

    //public virtual DbSet<SsnenvioPasivosMonedaExtranjera> SsnenvioPasivosMonedaExtranjeras { get; set; }

    //public virtual DbSet<SsnenvioPremiosCobrarRa> SsnenvioPremiosCobrarRas { get; set; }

    //public virtual DbSet<SsnenvioPresentacionesContable> SsnenvioPresentacionesContables { get; set; }

    //public virtual DbSet<SsnenvioProveedoresServiciosPago> SsnenvioProveedoresServiciosPagos { get; set; }

    //public virtual DbSet<SsnenvioReaseguro> SsnenvioReaseguros { get; set; }

    //public virtual DbSet<SsnenvioReservaJuiciosFuturosArt> SsnenvioReservaJuiciosFuturosArts { get; set; }

    //public virtual DbSet<Ssnespecy> Ssnespecies { get; set; }

    //public virtual DbSet<SsnestadoCapitalesMinimo> SsnestadoCapitalesMinimos { get; set; }

    //public virtual DbSet<SsnestadoCober> SsnestadoCobers { get; set; }

    //public virtual DbSet<SsnestadoCoberInvExc> SsnestadoCoberInvExcs { get; set; }

    //public virtual DbSet<SsnestadoCoberOtrosMasLoc> SsnestadoCoberOtrosMasLocs { get; set; }

    //public virtual DbSet<SsnestadoCoberOtrosMenosDeudasYct> SsnestadoCoberOtrosMenosDeudasYcts { get; set; }

    //public virtual DbSet<SsnestadoCoberOtrosMenosLoc> SsnestadoCoberOtrosMenosLocs { get; set; }

    //public virtual DbSet<SsnestadoCoberPfexc> SsnestadoCoberPfexcs { get; set; }

    //public virtual DbSet<SsnestadoFlujoEfectivo> SsnestadoFlujoEfectivos { get; set; }

    //public virtual DbSet<SsnevolucionPn> SsnevolucionPns { get; set; }

    //public virtual DbSet<Ssnfinanciera> Ssnfinancieras { get; set; }

    //public virtual DbSet<SsnfondoFiduciarioEnfermedadesProfesionale> SsnfondoFiduciarioEnfermedadesProfesionales { get; set; }

    //public virtual DbSet<Ssninmueble> Ssninmuebles { get; set; }

    //public virtual DbSet<SsninmuebleDestino> SsninmuebleDestinos { get; set; }

    //public virtual DbSet<Ssninversion> Ssninversions { get; set; }

    //public virtual DbSet<SsninversionCanje> SsninversionCanjes { get; set; }

    //public virtual DbSet<SsninversionCompra> SsninversionCompras { get; set; }

    //public virtual DbSet<SsninversionPlazoFijo> SsninversionPlazoFijos { get; set; }

    //public virtual DbSet<SsninversionPlazoFijo20250805> SsninversionPlazoFijo20250805s { get; set; }

    //public virtual DbSet<SsninversionStockCheque> SsninversionStockCheques { get; set; }

    //public virtual DbSet<SsninversionStockCheque202507040858> SsninversionStockCheque202507040858s { get; set; }

    //public virtual DbSet<SsninversionStockCheque20250805> SsninversionStockCheque20250805s { get; set; }

    //public virtual DbSet<SsninversionStockInversion> SsninversionStockInversions { get; set; }

    //public virtual DbSet<SsninversionStockInversion202507040858> SsninversionStockInversion202507040858s { get; set; }

    //public virtual DbSet<SsninversionStockInversion20250805> SsninversionStockInversion20250805s { get; set; }

    //public virtual DbSet<SsninversionStockPlazoFijo> SsninversionStockPlazoFijos { get; set; }

    //public virtual DbSet<SsninversionStockPlazoFijo202507040858> SsninversionStockPlazoFijo202507040858s { get; set; }

    //public virtual DbSet<SsninversionStockPlazoFijo20250805> SsninversionStockPlazoFijo20250805s { get; set; }

    //public virtual DbSet<SsninversionVentum> SsninversionVenta { get; set; }

    //public virtual DbSet<Ssnmonedum> Ssnmoneda { get; set; }

    //public virtual DbSet<SsnmontoSiniestrosArt> SsnmontoSiniestrosArts { get; set; }

    //public virtual DbSet<SsnotrasInversione> SsnotrasInversiones { get; set; }

    //public virtual DbSet<SsnotrosActivo> SsnotrosActivos { get; set; }

    //public virtual DbSet<SsnotrosActivosDef> SsnotrosActivosDefs { get; set; }

    //public virtual DbSet<SsnotrosCreditosDeudoresVario> SsnotrosCreditosDeudoresVarios { get; set; }

    //public virtual DbSet<SsnotrosCreditosPrevIncobrabilidad> SsnotrosCreditosPrevIncobrabilidads { get; set; }

    //public virtual DbSet<SsnotrosCreditosPsp> SsnotrosCreditosPsps { get; set; }

    //public virtual DbSet<SsnpasivoGlobalArt> SsnpasivoGlobalArts { get; set; }

    //public virtual DbSet<SsnpasivoReclamacionesJudicialesArt> SsnpasivoReclamacionesJudicialesArts { get; set; }

    //public virtual DbSet<SsnpasivosMonedaExtranjera> SsnpasivosMonedaExtranjeras { get; set; }

    //public virtual DbSet<SsnplanCuenta> SsnplanCuentas { get; set; }

    //public virtual DbSet<SsnpremiosCobrarRa> SsnpremiosCobrarRas { get; set; }

    //public virtual DbSet<SsnpresentacionesContable> SsnpresentacionesContables { get; set; }

    //public virtual DbSet<SsnproveedorServicio> SsnproveedorServicios { get; set; }

    //public virtual DbSet<SsnproveedoresServiciosPago> SsnproveedoresServiciosPagos { get; set; }

    //public virtual DbSet<Ssnreaseguro> Ssnreaseguros { get; set; }

    //public virtual DbSet<SsnreservaJuiciosFuturosArt> SsnreservaJuiciosFuturosArts { get; set; }

    //public virtual DbSet<SsnsubRamo> SsnsubRamos { get; set; }

    //public virtual DbSet<SsntipoCesion> SsntipoCesions { get; set; }

    //public virtual DbSet<SsntipoCuentum> SsntipoCuenta { get; set; }

    //public virtual DbSet<SsntipoExceso> SsntipoExcesos { get; set; }

    //public virtual DbSet<SvccActividad> SvccActividads { get; set; }

    //public virtual DbSet<SvccActividad202504070946> SvccActividad202504070946s { get; set; }

    //public virtual DbSet<SvccComprador> SvccCompradors { get; set; }

    //public virtual DbSet<SvccContratista202503281516> SvccContratista202503281516s { get; set; }

    //public virtual DbSet<SvccContratistum> SvccContratista { get; set; }

    //public virtual DbSet<SvccDosimetrium> SvccDosimetria { get; set; }

    //public virtual DbSet<SvccElementoProteccion> SvccElementoProteccions { get; set; }

    //public virtual DbSet<SvccEmpresaTercerizada202503281516> SvccEmpresaTercerizada202503281516s { get; set; }

    //public virtual DbSet<SvccEmpresaTercerizadum> SvccEmpresaTercerizada { get; set; }

    //public virtual DbSet<SvccEncargadoProteccion> SvccEncargadoProteccions { get; set; }

    //public virtual DbSet<SvccEquipoRadiologico> SvccEquipoRadiologicos { get; set; }

    //public virtual DbSet<SvccEstablecimientoDeclarado> SvccEstablecimientoDeclarados { get; set; }

    //public virtual DbSet<SvccEstablecimientoDeclarado202503281516> SvccEstablecimientoDeclarado202503281516s { get; set; }

    //public virtual DbSet<SvccEstudioAmbiental> SvccEstudioAmbientals { get; set; }

    //public virtual DbSet<SvccEstudioBiologico> SvccEstudioBiologicos { get; set; }

    //public virtual DbSet<SvccExamenMedico> SvccExamenMedicos { get; set; }

    //public virtual DbSet<SvccMedidaPreventiva> SvccMedidaPreventivas { get; set; }

    //public virtual DbSet<SvccPresentacion> SvccPresentacions { get; set; }

    //public virtual DbSet<SvccPresentacion202503281516> SvccPresentacion202503281516s { get; set; }

    //public virtual DbSet<SvccProveedor> SvccProveedors { get; set; }

    //public virtual DbSet<SvccPuesto> SvccPuestos { get; set; }

    //public virtual DbSet<SvccPuesto202503281516> SvccPuesto202503281516s { get; set; }

    //public virtual DbSet<SvccPuestoAfectado> SvccPuestoAfectados { get; set; }

    //public virtual DbSet<SvccPuestoAfectado202504070946> SvccPuestoAfectado202504070946s { get; set; }

    //public virtual DbSet<SvccResponsable> SvccResponsables { get; set; }

    //public virtual DbSet<SvccResponsable202503281516> SvccResponsable202503281516s { get; set; }

    //public virtual DbSet<SvccResponsableInstalacion> SvccResponsableInstalacions { get; set; }

    //public virtual DbSet<SvccResponsableUso> SvccResponsableUsos { get; set; }

    //public virtual DbSet<SvccSector> SvccSectors { get; set; }

    //public virtual DbSet<SvccSector202503281516> SvccSector202503281516s { get; set; }

    //public virtual DbSet<SvccSustancium> SvccSustancia { get; set; }

    //public virtual DbSet<SvccTrabajador> SvccTrabajadors { get; set; }

    //public virtual DbSet<SvccTrabajador202504070946> SvccTrabajador202504070946s { get; set; }

    //public virtual DbSet<SvccUtilizacion> SvccUtilizacions { get; set; }

    //public virtual DbSet<TasasUniforme> TasasUniformes { get; set; }

    //public virtual DbSet<Usuario> Usuarios { get; set; }

    //public virtual DbSet<UsuariosWeb> UsuariosWebs { get; set; }

    //public virtual DbSet<VAfipTransferencia> VAfipTransferencias { get; set; }

    //public virtual DbSet<VAvisoObra> VAvisoObras { get; set; }

    //public virtual DbSet<VAvisoObraUltimo> VAvisoObraUltimos { get; set; }

    //public virtual DbSet<VAvisoObraUltimoConfirmado> VAvisoObraUltimoConfirmados { get; set; }

    //public virtual DbSet<VCapitadora> VCapitadoras { get; set; }

    //public virtual DbSet<VCapitadoraZona> VCapitadoraZonas { get; set; }

    //public virtual DbSet<VCcmmcaso> VCcmmcasos { get; set; }

    //public virtual DbSet<VComercializador> VComercializadors { get; set; }

    //public virtual DbSet<VComercializadorCuentaCorriente> VComercializadorCuentaCorrientes { get; set; }

    //public virtual DbSet<VComercializadorCuentaCorrienteResuman> VComercializadorCuentaCorrienteResumen { get; set; }

    //public virtual DbSet<VComercializadorPeriodosPago> VComercializadorPeriodosPagos { get; set; }

    //public virtual DbSet<VDdjjafiliado> VDdjjafiliados { get; set; }

    //public virtual DbSet<VDdjjempresa> VDdjjempresas { get; set; }

    //public virtual DbSet<VDemandasJudiciale> VDemandasJudiciales { get; set; }

    //public virtual DbSet<VDenunciaInvestigacionesAt> VDenunciaInvestigacionesAts { get; set; }

    //public virtual DbSet<VEmpleador> VEmpleadors { get; set; }

    //public virtual DbSet<VEmpleadorDdjj> VEmpleadorDdjjs { get; set; }

    //public virtual DbSet<VEmpleadorDdjj202409231744> VEmpleadorDdjj202409231744s { get; set; }

    //public virtual DbSet<VEmpleadorDdjj20241210> VEmpleadorDdjj20241210s { get; set; }

    //public virtual DbSet<VEmpleadorDdjj240715> VEmpleadorDdjj240715s { get; set; }

    //public virtual DbSet<VEmpleadorDdjj250204> VEmpleadorDdjj250204s { get; set; }

    //public virtual DbSet<VEmpleadorDdjj250205> VEmpleadorDdjj250205s { get; set; }

    //public virtual DbSet<VEmpleadorPagosComercializador> VEmpleadorPagosComercializadors { get; set; }

    //public virtual DbSet<VExamenesPeriodico> VExamenesPeriodicos { get; set; }

    //public virtual DbSet<VExamenesPeriodicosTrabajadore> VExamenesPeriodicosTrabajadores { get; set; }

    //public virtual DbSet<VExamenesPeriodicosTrabajadoresExamene> VExamenesPeriodicosTrabajadoresExamenes { get; set; }

    //public virtual DbSet<VFirmante> VFirmantes { get; set; }

    //public virtual DbSet<VFormulariosRar> VFormulariosRars { get; set; }

    //public virtual DbSet<VPesecaratula> VPesecaratulas { get; set; }

    //public virtual DbSet<VPoliza> VPolizas { get; set; }

    //public virtual DbSet<VPrestador> VPrestadors { get; set; }

    //public virtual DbSet<VPreventor> VPreventors { get; set; }

    //public virtual DbSet<VProvCtaCteProveedor> VProvCtaCteProveedors { get; set; }

    //public virtual DbSet<VProvEntidadFinanciera> VProvEntidadFinancieras { get; set; }

    //public virtual DbSet<VProveedor> VProveedors { get; set; }

    //public virtual DbSet<VRefEmpleadorRegimene> VRefEmpleadorRegimenes { get; set; }

    //public virtual DbSet<VRefEstablecimiento> VRefEstablecimientos { get; set; }

    //public virtual DbSet<VRefVisitasIncumplimientosMotivo> VRefVisitasIncumplimientosMotivos { get; set; }

    //public virtual DbSet<VSiniestro> VSiniestros { get; set; }

    //public virtual DbSet<VSiniestrosEmpleador> VSiniestrosEmpleadors { get; set; }

    //public virtual DbSet<VSiniestrosEmpleador250516> VSiniestrosEmpleador250516s { get; set; }

    //public virtual DbSet<VSiniestrosEmpleador250529> VSiniestrosEmpleador250529s { get; set; }

    //public virtual DbSet<VSiniestrosEmpleadorInstancia> VSiniestrosEmpleadorInstancias { get; set; }

    //public virtual DbSet<VSiniestrosEmpleadorInstancias250516> VSiniestrosEmpleadorInstancias250516s { get; set; }

    //public virtual DbSet<VSiniestrosWeb> VSiniestrosWebs { get; set; }

    //public virtual DbSet<VSiniestrosWeb230925> VSiniestrosWeb230925s { get; set; }

    //public virtual DbSet<VSrtcomisionesMedica> VSrtcomisionesMedicas { get; set; }

    //public virtual DbSet<VSrtformularios771> VSrtformularios771s { get; set; }

    //public virtual DbSet<VSrtloteAvisoObra> VSrtloteAvisoObras { get; set; }

    //public virtual DbSet<VSrtloteDemandasJudiciale> VSrtloteDemandasJudiciales { get; set; }

    //public virtual DbSet<VSrtloteInvestigacionAt> VSrtloteInvestigacionAts { get; set; }

    //public virtual DbSet<VSrtlotePese> VSrtlotePeses { get; set; }

    //public virtual DbSet<VSrtloteVisita> VSrtloteVisitas { get; set; }

    //public virtual DbSet<VSrtpolizaMovimiento> VSrtpolizaMovimientos { get; set; }

    //public virtual DbSet<VSvccActividad> VSvccActividads { get; set; }

    //public virtual DbSet<VSvccElementoProteccion> VSvccElementoProteccions { get; set; }

    //public virtual DbSet<VSvccEmpresaTercerizadum> VSvccEmpresaTercerizada { get; set; }

    //public virtual DbSet<VSvccEquipoRadiologico> VSvccEquipoRadiologicos { get; set; }

    //public virtual DbSet<VSvccEstablecimientoDeclarado> VSvccEstablecimientoDeclarados { get; set; }

    //public virtual DbSet<VSvccEstudioAmbiental> VSvccEstudioAmbientals { get; set; }

    //public virtual DbSet<VSvccEstudioBiologico> VSvccEstudioBiologicos { get; set; }

    //public virtual DbSet<VSvccExamenMedico> VSvccExamenMedicos { get; set; }

    //public virtual DbSet<VSvccMedidaPreventiva> VSvccMedidaPreventivas { get; set; }

    //public virtual DbSet<VSvccPresentacionUltimo> VSvccPresentacionUltimos { get; set; }

    //public virtual DbSet<VSvccPuestoAfectado> VSvccPuestoAfectados { get; set; }

    //public virtual DbSet<VSvccResponsable> VSvccResponsables { get; set; }

    //public virtual DbSet<VSvccSustancium> VSvccSustancia { get; set; }

    //public virtual DbSet<VSvccTrabajador> VSvccTrabajadors { get; set; }

    //public virtual DbSet<VSvccUtilizacion> VSvccUtilizacions { get; set; }

    //public virtual DbSet<VVisita> VVisitas { get; set; }

    //public virtual DbSet<VVisitasIncumplimiento> VVisitasIncumplimientos { get; set; }

    //public virtual DbSet<VersionElemento> VersionElementos { get; set; }

    //public virtual DbSet<VersionItem> VersionItems { get; set; }

    //public virtual DbSet<VersionNumero> VersionNumeros { get; set; }

    //public virtual DbSet<ViewConsultaCcmm> ViewConsultaCcmms { get; set; }

    //public virtual DbSet<Visita> Visitas { get; set; }

    //public virtual DbSet<VisitasIncumplimiento> VisitasIncumplimientos { get; set; }

    //public virtual DbSet<VwAtencionAlPublico> VwAtencionAlPublicos { get; set; }

    //public virtual DbSet<XC1> XC1s { get; set; }

    //public virtual DbSet<XC2> XC2s { get; set; }

    //public virtual DbSet<XC3> XC3s { get; set; }

    //public virtual DbSet<XC4> XC4s { get; set; }

    //public virtual DbSet<XDeterminativa> XDeterminativas { get; set; }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    modelBuilder.UseCollation("Modern_Spanish_CI_AS");

    //    modelBuilder.Entity<AfiTransferenciaDetalleDium>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("AfiTransferenciaDetalleDia");

    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TotalFecha).HasColumnType("decimal(15, 2)");
    //    });

    //    modelBuilder.Entity<AfiTransferenciaTotalDium>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("AfiTransferenciaTotalDia");

    //        entity.Property(e => e.TotalFecha).HasColumnType("decimal(15, 2)");
    //    });

    //    modelBuilder.Entity<AfiliadoCuentaCorriente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AfiCta_PorInterno");

    //        entity.ToTable("AfiliadoCuentaCorriente");

    //        entity.Property(e => e.Art).HasColumnName("ART");
    //        entity.Property(e => e.Cuilsituacion).HasColumnName("CUILSituacion");
    //        entity.Property(e => e.Sac).HasColumnName("SAC");
    //    });

    //    modelBuilder.Entity<AfiliadoCuentaCorriente202311030928>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("AfiliadoCuentaCorriente_202311030928");

    //        entity.Property(e => e.Art).HasColumnName("ART");
    //        entity.Property(e => e.Cuilsituacion).HasColumnName("CUILSituacion");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.Sac).HasColumnName("SAC");
    //    });

    //    modelBuilder.Entity<AfiliadoDato>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoAfiliadoDatos");

    //        entity.ToTable(tb => tb.HasTrigger("T_UsuariosWeb_AfiDat"));

    //        entity.HasIndex(e => e.Cuil, "Afi_PorCUIL").IsUnique();

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(500)
    //            .IsFixedLength();
    //        entity.Property(e => e.DocTipo)
    //            .HasMaxLength(5)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioCalle).HasMaxLength(50);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EMail)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("eMail");
    //        entity.Property(e => e.EstadoCivil)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Sexo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Telefono).HasMaxLength(50);
    //    });

    //    modelBuilder.Entity<AfipArchivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("AfipArchivo");

    //        entity.Property(e => e.NombreArchivo)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoArchivo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<AfipDeterminativa>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoAfipDeterminativa");

    //        entity.ToTable("AfipDeterminativa");

    //        entity.Property(e => e.Art).HasColumnName("ART");
    //        entity.Property(e => e.CodRectificativa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<AfipDeterminativaAfiliadoCuentaCorriente202311030929>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("AfipDeterminativa_AfiliadoCuentaCorriente_202311030929");

    //        entity.Property(e => e.Art).HasColumnName("ART");
    //        entity.Property(e => e.CodRectificativa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //    });

    //    modelBuilder.Entity<AfipDeterminativaOr>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("AfipDeterminativaOR");

    //        entity.Property(e => e.Art).HasColumnName("ART");
    //        entity.Property(e => e.CodRectificativa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<AfipTransferencia>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoAfipTransferencias");

    //        entity.Property(e => e.Banco)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodSucursal)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IndDbCr)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OrganismoDestino)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AfipTransferenciasFecha>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AfiTransfFecha_PorInterno");

    //        entity.ToTable("AfipTransferenciasFecha");

    //        entity.Property(e => e.Cod312)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Com)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("COM");
    //        entity.Property(e => e.Gto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("GTO");
    //        entity.Property(e => e.ImpGto).HasColumnName("ImpGTO");
    //        entity.Property(e => e.L51)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AfipTransferenciasFecha2>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInterno");

    //        entity.ToTable("AfipTransferenciasFecha2");

    //        entity.HasIndex(e => e.FechProc, "PorFecha");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Cod312)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Com)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("COM");
    //        entity.Property(e => e.Gto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("GTO");
    //        entity.Property(e => e.ImpGto).HasColumnName("ImpGTO");
    //        entity.Property(e => e.L51)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AfiprelacionesLaborale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AFIPRelLab_PorInterno");

    //        entity.ToTable("AFIPRelacionesLaborales");

    //        entity.HasIndex(e => e.AfipArchivoInterno, "AFIPRelLab_PorAfipArchivoInterno");

    //        entity.Property(e => e.Registro).IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AspNetRole>(entity =>
    //    {
    //        entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
    //            .IsUnique()
    //            .HasFilter("([NormalizedName] IS NOT NULL)");

    //        entity.Property(e => e.Name).HasMaxLength(256);
    //        entity.Property(e => e.NormalizedName).HasMaxLength(256);
    //    });

    //    modelBuilder.Entity<AspNetRoleClaim>(entity =>
    //    {
    //        entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

    //        entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
    //    });

    //    modelBuilder.Entity<AspNetUser>(entity =>
    //    {
    //        entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

    //        entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
    //            .IsUnique()
    //            .HasFilter("([NormalizedUserName] IS NOT NULL)");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Email).HasMaxLength(256);
    //        entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
    //        entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
    //        entity.Property(e => e.UserName).HasMaxLength(256);

    //        entity.HasMany(d => d.Roles).WithMany(p => p.Users)
    //            .UsingEntity<Dictionary<string, object>>(
    //                "AspNetUserRole",
    //                r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
    //                l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
    //                j =>
    //                {
    //                    j.HasKey("UserId", "RoleId");
    //                    j.ToTable("AspNetUserRoles");
    //                    j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
    //                });
    //    });

    //    modelBuilder.Entity<AspNetUserClaim>(entity =>
    //    {
    //        entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

    //        entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
    //    });

    //    modelBuilder.Entity<AspNetUserLogin>(entity =>
    //    {
    //        entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

    //        entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

    //        entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
    //    });

    //    modelBuilder.Entity<AspNetUserToken>(entity =>
    //    {
    //        entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

    //        entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
    //    });

    //    modelBuilder.Entity<AuditoriaArchivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AudArc_PorInterno");

    //        entity.HasIndex(e => e.ArchivoNombre, "AudArc_PorArchivoNombre");

    //        entity.HasIndex(e => e.CampoPrimario, "AudArc_PorCampoPrimario");

    //        entity.HasIndex(e => e.EquipoNombre, "AudArc_PorEquipoNombre");

    //        entity.HasIndex(e => e.EventoFechaHora, "AudArc_PorEventoFechaHora");

    //        entity.HasIndex(e => e.ProcesoNombre, "AudArc_PorProcesoNombre");

    //        entity.HasIndex(e => e.UsuarioDocumento, "AudArc_PorUsuarioDocumento");

    //        entity.HasIndex(e => e.UsuarioInterno, "AudArc_PorUsuarioInterno");

    //        entity.HasIndex(e => e.UsuarioNombre, "AudArc_PorUsuarioNombre");

    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EquipoNombre)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ErrorCodigo)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ErrorMensaje)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EventoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.ExeNombre)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ExeVersion)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProcesoNombre)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.UsuarioNombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AuditoriaArchivosDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AudArcDet_PorInterno");

    //        entity.ToTable("AuditoriaArchivosDetalle");

    //        entity.HasIndex(e => e.AuditoriaArchivosInterno, "AudArcDet_PorAuditoriaArchivosInterno");

    //        entity.HasIndex(e => e.CampoNombre, "AudArcDet_PorCampoNombre");

    //        entity.Property(e => e.CampoNombre)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CampoValor).IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AuditoriaDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AudDet_PorInterno");

    //        entity.ToTable("AuditoriaDetalle");

    //        entity.HasIndex(e => new { e.AuditoriaInterno, e.Interno }, "AudDet_PorAuditoriaInterno");

    //        entity.Property(e => e.Blob).HasColumnType("image");
    //        entity.Property(e => e.Campo)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Valor).HasColumnType("text");
    //    });

    //    modelBuilder.Entity<Auditorium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Aud_PorInterno");

    //        entity.HasIndex(e => new { e.Archivo, e.Interno }, "Aud_PorArchivo");

    //        entity.HasIndex(e => new { e.AutDocumentoInterno, e.Interno }, "Aud_PorAutDocumento");

    //        entity.HasIndex(e => new { e.FechaHora, e.Interno }, "Aud_PorFechaHora");

    //        entity.HasIndex(e => new { e.Proceso, e.Interno }, "Aud_PorProceso");

    //        entity.Property(e => e.Archivo)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Equipo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ErrorMensaje)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Proceso)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AutDocumento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AutDoc_x_Interno");

    //        entity.ToTable("AutDocumento");

    //        entity.HasIndex(e => e.Documento, "AutDoc_x_Documento").IsUnique();

    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AutDocumentoConexion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AutDocCon_PorInterno");

    //        entity.ToTable("AutDocumentoConexion");

    //        entity.Property(e => e.AutDocumentoNombre)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConexionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.ConexionTipo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DesconexionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.DesconexionTipo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<AutDocumentoSector>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AutDocSec_x_Interno");

    //        entity.ToTable("AutDocumentoSector");

    //        entity.HasIndex(e => new { e.InternoDocumento, e.InternoSector }, "AutDocSec_x_Documento_Sector");

    //        entity.HasIndex(e => e.Vigente, "AutDocSec_x_Vigente");
    //    });

    //    modelBuilder.Entity<AutDocumentoTarea>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AutDocTar_x_Interno");

    //        entity.ToTable("AutDocumentoTarea");

    //        entity.HasIndex(e => e.InternoDocumento, "AutDocTar_x_Documento");

    //        entity.HasIndex(e => new { e.InternoDocumento, e.InternoTarea }, "AutDocTar_x_Documento_Tarea").IsUnique();

    //        entity.HasIndex(e => new { e.InternoTarea, e.InternoDocumento }, "AutDocTar_x_Tarea_Documento").IsUnique();
    //    });

    //    modelBuilder.Entity<AutParametro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoParametro");

    //        entity.ToTable("AutParametro");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Fecha)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<AutTarea>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AutTar_x_Interno");

    //        entity.ToTable("AutTarea");

    //        entity.HasIndex(e => e.Codigo, "AutTar_x_Codigo").IsUnique();

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Aux>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("Aux");

    //        entity.Property(e => e.Aux2)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<AvisoObra>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("AviObr_PorInterno");

    //        entity.ToTable("AvisoObra", tb => tb.HasTrigger("AviObr_T_I_I_ObraNumero_ObraSecuencia"));

    //        entity.HasIndex(e => e.ConfirmacionFecha, "AviObr_PorConfirmacionFecha");

    //        entity.HasIndex(e => e.EmpleadorCuit, "AviObr_PorEmpleadorCUIT");

    //        entity.HasIndex(e => new { e.ObraNumero, e.ObraSecuencia }, "AviObr_PorObraNumero");

    //        entity.HasIndex(e => e.ObraTipo, "AviObr_PorObraTipo");

    //        entity.HasIndex(e => e.RecepcionFecha, "AviObr_PorRecepcionFecha");

    //        entity.Property(e => e.ActAlbanileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAltaMediaTension)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAscensores)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActDemolicion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActElectricidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActEstructMetalicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActExcavacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActHa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ActHA");
    //        entity.Property(e => e.ActInstalaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMayorMilSupCubierta)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMediosIzaje)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMontajesElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActOtros)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ActPintura)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActSilletas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifComerciales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifOficinas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifPisosMultiples)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEscuelas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqHospitales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqUrbanizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqViviendas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DireccionCalleRuta)
    //            .HasMaxLength(75)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("DireccionCPA");
    //        entity.Property(e => e.DireccionDeptoPartido)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionLocalidad)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionNumero)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DuctosEstaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosTuberias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngCivAeropuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAlcantarillas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAutopistas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCalles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCaminos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrFerroviarias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrHidraulicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuentes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivTuneles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndDestileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndGenElectrica)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndManufUrbana)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndMineria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstExcavaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstAireAcon)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstHidrGas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstReparaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesComunicaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesTransElectAv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectAV");
    //        entity.Property(e => e.RedesTransElectBv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectBV");
    //    });

    //    modelBuilder.Entity<CantidadesAgrupadasCiiu>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CanAgrCIIU_PorInterno");

    //        entity.ToTable("CantidadesAgrupadasCIIU");

    //        entity.Property(e => e.Alta).HasColumnType("datetime");
    //        entity.Property(e => e.CantidadCuit).HasColumnName("CantidadCUIT");
    //        entity.Property(e => e.CantidadEstablecimientosGrupoPyMes).HasColumnName("CantidadEstablecimientosGrupoPyMEs");
    //        entity.Property(e => e.CantidadEstablecimientosRar).HasColumnName("CantidadEstablecimientosRAR");
    //        entity.Property(e => e.CantidadEstablecimientosRgrl).HasColumnName("CantidadEstablecimientosRGRL");
    //        entity.Property(e => e.Ciiu1).HasColumnName("CIIU1");
    //        entity.Property(e => e.Modificacion).HasColumnType("datetime");
    //        entity.Property(e => e.Observacion)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<CantidadesEstablecimientosProvincium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CanEstPro_PorInterno");

    //        entity.Property(e => e.Alta).HasColumnType("datetime");
    //        entity.Property(e => e.Modificacion).HasColumnType("datetime");
    //        entity.Property(e => e.Observacion)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<CantidadesMontosPresupuestado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CanMonPre_PorInterno");

    //        entity.Property(e => e.Alta).HasColumnType("datetime");
    //        entity.Property(e => e.Modificacion).HasColumnType("datetime");
    //        entity.Property(e => e.Observacion)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Capacitacione>(entity =>
    //    {
    //        entity.HasKey(e => e.CapacitacionesId);

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<CapacitacionesEmpleador>(entity =>
    //    {
    //        entity.ToTable("CapacitacionesEmpleador");

    //        entity.Property(e => e.Cuitempleador).HasColumnName("CUITEmpleador");
    //        entity.Property(e => e.FechaAcredito).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<CapacitacionesPregunta>(entity =>
    //    {
    //        entity.HasKey(e => e.CapacitacionesPreguntasId).HasName("PK_CapacitacionesCuestionarios");
    //    });

    //    modelBuilder.Entity<CapacitacionesUsuario>(entity =>
    //    {
    //        entity.HasKey(e => e.CapacitacionesUsuariosId);

    //        entity.Property(e => e.Calificacion).HasColumnType("decimal(18, 2)");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //    });

    //    modelBuilder.Entity<Ccmmcaso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CCMMCas_PorInterno");

    //        entity.ToTable("CCMMCasos");

    //        entity.HasIndex(e => e.DenunciaInterno, "CCMMCas_PorDenunciaInterno");

    //        entity.HasIndex(e => e.Estado, "CCMMCas_PorEstado");

    //        entity.HasIndex(e => e.MotivoCodigo, "CCMMCas_PorMotivoCodigo");

    //        entity.HasIndex(e => e.NroCaso, "CCMMCas_PorNroCaso").IsUnique();

    //        entity.HasIndex(e => e.TipoCodigo, "CCMMCas_PorTipoCodigo");

    //        entity.Property(e => e.Expediente)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.HonLetrApellidoNombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.HonLetrCuil).HasColumnName("HonLetrCUIL");
    //        entity.Property(e => e.HonLetrDomicilioElectronico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.HonLetrTelefono)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<CcmmcasosAdjunto>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CCMMCasAdj_PorInterno");

    //        entity.ToTable("CCMMCasosAdjuntos");

    //        entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasAdj_PorCCMMCasosInterno");

    //        entity.HasIndex(e => e.TipoInterno, "CCMMCasAdj_PorTipoInterno");

    //        entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<CcmmcasosCaratulaExpediente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CCMMCasCarExp_PorInterno");

    //        entity.ToTable("CCMMCasosCaratulaExpediente");

    //        entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasCarExp_PorCCMMCasosInterno");

    //        entity.HasIndex(e => e.EnvioFechaHora, "CCMMCasCarExp_PorEnvioFechaHora");

    //        entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
    //        entity.Property(e => e.EnvioCelular)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnvioComisionMedica)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnvioContingencia)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnvioDomicilioDelDamnificado)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnvioEmail)
    //            .HasMaxLength(255)
    //            .IsUnicode(false)
    //            .HasColumnName("EnvioEMail");
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.EnvioRelato)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnvioTelefono)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespuestaComisionMedica)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespuestaDomicilio)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespuestaExpediente)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespuestaFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.RespuestaNombreyApellidoDamnificado)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<CcmmcasosTipoDeterminacionIncapacidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CCMMCasTipDetInc_PorInterno");

    //        entity.ToTable("CCMMCasosTipoDeterminacionIncapacidad");

    //        entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasTipDetInc_PorCCMMCasosInterno").IsUnique();

    //        entity.Property(e => e.AudHomoAccesoAudiencia)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoApelacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AudHomoApelacionAnteQuien)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoApelacionQuienApela)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.AudHomoNoRealizadaMotivo)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoRealizadaApellidoNombre)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoRealizadaCuil).HasColumnName("AudHomoRealizadaCUIL");
    //        entity.Property(e => e.AudHomoRealizadaDomicilioElectronico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoRealizadaTelefono)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudMediFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.AudMediPeritoMedicoApellido)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudMediPeritoMedicoNombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
    //        entity.Property(e => e.DicMediCaracter)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DicMediContinuarPrestaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DicMediInterponerRecurso)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DicMediResuelveCmj)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("DicMediResuelveCMJ");
    //    });

    //    modelBuilder.Entity<CcmmcasosTipoValoracionDanio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("CCMMCasTipValDan_PorInterno");

    //        entity.ToTable("CCMMCasosTipoValoracionDanio");

    //        entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasTipValDan_PorCCMMCasosInterno").IsUnique();

    //        entity.Property(e => e.AcuHomoJuicioExpediente)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoAccesoAudiencia)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoApoderadoInterviniente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AudHomoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.AudHomoHomologado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AudMediFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
    //        entity.Property(e => e.Ilp).HasColumnName("ILP");
    //        entity.Property(e => e.Ilp1).HasColumnName("ILP1");
    //        entity.Property(e => e.JunMediAcuerdo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.JunMediLetrado)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.JunMediObservaciones)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Conciliadore>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Conc_PorInterno");

    //        entity.HasIndex(e => e.Codigo, "Conc_PorCodigo").IsUnique();

    //        entity.Property(e => e.Apellido)
    //            .HasMaxLength(120)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Domicilio)
    //            .HasMaxLength(120)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(120)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Consulta20220802>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("Consulta20220802_PorId");

    //        entity.ToTable("Consulta20220802");

    //        entity.HasIndex(e => e.Cuil, "Consulta20220802_PorCUIL");

    //        entity.HasIndex(e => e.Cuit, "Consulta20220802_PorCUIT");

    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //    });

    //    modelBuilder.Entity<Consulta202208022>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("Consulta20220802_2_PorId");

    //        entity.ToTable("Consulta20220802_2");

    //        entity.HasIndex(e => e.Cuil, "Consulta20220802_2_PorCUIL");

    //        entity.HasIndex(e => e.Cuit, "Consulta20220802_2_PorCUIT");

    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //    });

    //    modelBuilder.Entity<CtaCtePago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Concepto).HasMaxLength(50);
    //    });

    //    modelBuilder.Entity<CtaCteRetencione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Concepto).HasMaxLength(50);
    //    });

    //    modelBuilder.Entity<CtaCteTiposPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("CtaCteTiposPago");

    //        entity.Property(e => e.Descripcion).HasMaxLength(50);
    //    });

    //    modelBuilder.Entity<CtaCteTiposRetencion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("CtaCteTiposRetencion");

    //        entity.Property(e => e.Descripcion).HasMaxLength(50);
    //    });

    //    modelBuilder.Entity<Cuestionario>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.BreakPdf).HasColumnName("BreakPDF");
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Pregunta)
    //            .HasMaxLength(400)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<DemandasJudiciale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DemJud_PorInterno");

    //        entity.HasIndex(e => e.DenunciaInterno, "DemJud_PorDenunciaInterno");

    //        entity.Property(e => e.AccidentePrevio)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AltaProfMediacionPrevia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CasoDudoso)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CoberturaPmi)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("CoberturaPMI");
    //        entity.Property(e => e.DocumentacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.MediacionConciliada)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NotiSrtanexoArchivos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTAnexoArchivos");
    //        entity.Property(e => e.NotiSrtanexoArchivosFecha).HasColumnName("NotiSRTAnexoArchivosFecha");
    //        entity.Property(e => e.NotiSrtanexoArchivosPlazo).HasColumnName("NotiSRTAnexoArchivosPlazo");
    //        entity.Property(e => e.NotiSrtcambiaLetradoPerito)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCambiaLetradoPerito");
    //        entity.Property(e => e.NotiSrtcambiaLetradoPeritoFecha).HasColumnName("NotiSRTCambiaLetradoPeritoFecha");
    //        entity.Property(e => e.NotiSrtcambiaLetradoPeritoPlazo).HasColumnName("NotiSRTCambiaLetradoPeritoPlazo");
    //        entity.Property(e => e.NotiSrtcargaDatosSistema)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCargaDatosSistema");
    //        entity.Property(e => e.NotiSrtcargaDatosSistemaFecha).HasColumnName("NotiSRTCargaDatosSistemaFecha");
    //        entity.Property(e => e.NotiSrtcargaDatosSistemaPlazo).HasColumnName("NotiSRTCargaDatosSistemaPlazo");
    //        entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCargaProfesionalesIntervinientes");
    //        entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesFecha).HasColumnName("NotiSRTCargaProfesionalesIntervinientesFecha");
    //        entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesPlazo).HasColumnName("NotiSRTCargaProfesionalesIntervinientesPlazo");
    //        entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferibles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCargarDatosObligatoriosDiferibles");
    //        entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesFecha).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesFecha");
    //        entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesPlazo).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesPlazo");
    //        entity.Property(e => e.NotiSrtinformarActuacionJudicial)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTInformarActuacionJudicial");
    //        entity.Property(e => e.NotiSrtinformarDictamen)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTInformarDictamen");
    //        entity.Property(e => e.NotiSrtinformarDictamenFecha).HasColumnName("NotiSRTInformarDictamenFecha");
    //        entity.Property(e => e.NotiSrtinformarDictamenPlazo).HasColumnName("NotiSRTInformarDictamenPlazo");
    //        entity.Property(e => e.RubricadoAsentarDatosSegunRaj).HasColumnName("RubricadoAsentarDatosSegunRAJ");
    //        entity.Property(e => e.RubricadoAsentarMediacionRaj).HasColumnName("RubricadoAsentarMediacionRAJ");
    //        entity.Property(e => e.SiniSinAltaRegistroMediacionRaj).HasColumnName("SiniSinAltaRegistroMediacionRAJ");
    //        entity.Property(e => e.SiniestroAlta)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SiniestroRechazado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<DemandasJudicialesActuacionesJudiciale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DemJudActJud_PorInterno");

    //        entity.HasIndex(e => e.DemandasJudicialesInterno, "DemJudActJud_PorDemandasJudicialesInterno");

    //        entity.Property(e => e.ActuacionArt)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ActuacionART");
    //        entity.Property(e => e.CaracterArt).HasColumnName("CaracterART");
    //        entity.Property(e => e.Caratula)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CertificadosMedicos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ContingenciaReclamada1)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ContingenciaReclamada2)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ContingenciaReclamada3)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CorteProvincialAjustaBaremo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CorteProvincialSentencia)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CorteSupremaAjustaBaremo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CorteSupremaSentencia)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DenunciaPenal)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DenunciaPenalDepartamentoJudicial)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DenunciaPenalExpedienteNumero)
    //            .HasMaxLength(18)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DepartamentoJudicial)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnfermedadReclamada1)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnfermedadReclamada2)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnfermedadReclamada3)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstudiosMedicos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ExamenFisicoArt)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ExamenFisicoART");
    //        entity.Property(e => e.ExpedienteNro)
    //            .HasMaxLength(18)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.InstanciaPrimeraAjustaBaremo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.InstanciaPrimeraSentencia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.InstanciaSegundaAjustaBaremo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.InstanciaSegundaSentencia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LitigioTrazadorNumero)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.MontoReclamadoIndeterminado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObjetoReclamo1)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ObjetoReclamo2)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ObjetoReclamo3)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SecloNumeroMediacionPrevia)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.VinculoLaboral)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<DemandasJudicialesActuacionesProfesionale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DemActPro_PorInterno");

    //        entity.HasIndex(e => e.DemandasJudicialesInterno, "DemActPro_PorDemandasJudicialesInterno");

    //        entity.Property(e => e.DomicilioConstituido)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstudioJuridico)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ExpedienteJudicialNumero)
    //            .HasMaxLength(18)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ProfesionalApellido)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProfesionalCuit).HasColumnName("ProfesionalCUIT");
    //        entity.Property(e => e.ProfesionalId)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProfesionalMatricula)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProfesionalNombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProfesionalTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SecloNumeroMediacionPrevia)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<DemandasJudicialesConciliacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DemJudCon_PorInterno");

    //        entity.ToTable("DemandasJudicialesConciliacion");

    //        entity.HasIndex(e => e.DemandasJudicialesInterno, "DemJudCon_PorDemandasJudicialesInterno");

    //        entity.Property(e => e.Caratula)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConciliacionEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ConciliacionInstanciaExpedienteNumero)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConciliacionServicio)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ConciliadorApellido)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConciliadorCodigo)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConciliadorNombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ContingenciaReclamada1)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ContingenciaReclamada2)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ContingenciaReclamada3)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CuilDni).HasColumnName("CuilDNI");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.MinisterioSecretariaCodigo)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ReclamadoMontoIndeterminado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SinSiniestro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<DenunciaInstanciaAuditorium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DenInstAud_PorInterno");

    //        entity.Property(e => e.AuditorNombre)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AutorizacionEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<DenunciaInstanciaImagene>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Imagen).HasColumnType("image");
    //    });

    //    modelBuilder.Entity<DenunciaInstanciaReingreso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DenInstRg_PorInterno");

    //        entity.ToTable("DenunciaInstanciaReingreso");

    //        entity.HasIndex(e => e.DenInstInterno, "DenInstRg_PorDenInst_Interno");

    //        entity.Property(e => e.DenInstInterno).HasColumnName("DenInst_Interno");
    //        entity.Property(e => e.MotivoAltaFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.MotivoDenegacion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.MotivoIndicaciones)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<DenunciaInstanciaReintegro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DenInstRt_PorInterno");

    //        entity.ToTable("DenunciaInstanciaReintegro");

    //        entity.HasIndex(e => e.DenInstInterno, "DenInstRt_PorDenInst_Interno");

    //        entity.Property(e => e.Beneficiario)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DenInstInterno).HasColumnName("DenInst_Interno");
    //        entity.Property(e => e.NroCuenta)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SolicitanteCuit).HasColumnName("SolicitanteCUIT");
    //        entity.Property(e => e.TipoDeCuenta)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Totales).HasColumnType("decimal(14, 2)");
    //    });

    //    modelBuilder.Entity<DenunciaInstanciaReintegroDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("DenInstRtDet_PorInterno");

    //        entity.ToTable("DenunciaInstanciaReintegroDetalle");

    //        entity.HasIndex(e => new { e.DenInstRtInterno, e.Secuencia }, "DenInstRtDet_PorDenInstRt_Interno").IsUnique();

    //        entity.HasIndex(e => e.DenInstInterno, "DenInstRtDet_PorDenInst_Interno");

    //        entity.Property(e => e.DenInstInterno).HasColumnName("DenInst_Interno");
    //        entity.Property(e => e.DenInstRtInterno).HasColumnName("DenInstRt_Interno");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Factura)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Monto).HasColumnType("decimal(14, 2)");
    //    });

    //    modelBuilder.Entity<DenunciaInstancium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoDenunciaInstancia");

    //        entity.Property(e => e.AutorizacionEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Formulario).HasColumnType("image");
    //        entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TipoInstancia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TrasladoIdaDesdeDirBarrio)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaDesdeDirCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaDesdeDirEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaDesdeDirEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaDesdeDirNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaHastaDirBarrio)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaHastaDirCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaHastaDirEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaHastaDirEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoIdaHastaDirNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoPrestadorCuit).HasColumnName("TrasladoPrestadorCUIT");
    //        entity.Property(e => e.TrasladoTipo)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaDesdeDirBarrio)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaDesdeDirCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaDesdeDirEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaDesdeDirEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaDesdeDirNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaHastaDirBarrio)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaHastaDirCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaHastaDirEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaHastaDirEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrasladoVueltaHastaDirNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<DenunciaSiniestro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoDenunciaSiniestro");

    //        entity.ToTable("DenunciaSiniestro");

    //        entity.Property(e => e.AccidenteCalle)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccidenteCodLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccidenteDpto)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccidenteEntreCalle1)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccidenteEntreCalle2)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccidenteNro)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccidentePiso)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiCbu).HasColumnName("AfiCBU");
    //        entity.Property(e => e.AfiJornadaHabitual)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiManoHabil)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiSituacionContractual)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiTurnoHabitual)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CeseIltfecha).HasColumnName("CeseILTFecha");
    //        entity.Property(e => e.CeseIltmotivo)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CeseILTMotivo");
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(501)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cronico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DefuncionFecha).HasColumnType("datetime");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.Diagnostico1)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Diagnostico2)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Diagnostico3)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnViaPublica)
    //            .HasMaxLength(40)
    //            .IsFixedLength();
    //        entity.Property(e => e.EpagenteCausante).HasColumnName("EPAgenteCausante");
    //        entity.Property(e => e.EpcodigoExamenDeteccion)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("EPCodigoExamenDeteccion");
    //        entity.Property(e => e.EpexamenPeriodico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("EPExamenPeriodico");
    //        entity.Property(e => e.EpfechaDiagnostico).HasColumnName("EPFechaDiagnostico");
    //        entity.Property(e => e.EpfechaDiagnostico1).HasColumnName("EPFechaDiagnostico1");
    //        entity.Property(e => e.EpfechaDiagnostico2).HasColumnName("EPFechaDiagnostico2");
    //        entity.Property(e => e.EpfechaDiagnostico3).HasColumnName("EPFechaDiagnostico3");
    //        entity.Property(e => e.EpfechaUltimoExamen).HasColumnName("EPFechaUltimoExamen");
    //        entity.Property(e => e.EpmesesExposicion).HasColumnName("EPMesesExposicion");
    //        entity.Property(e => e.Eptipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength()
    //            .HasColumnName("EPTipo");
    //        entity.Property(e => e.Especialidad1)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Especialidad2)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Especialidad3)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstresPostraumatico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ExpedienteNumero)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.FormaIngreso)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.GranInvalidez)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.HorarioJornada)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.HorarioRotativo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IncapacidadLaboralPermanenteTipo)
    //            .HasMaxLength(4)
    //            .IsFixedLength();
    //        entity.Property(e => e.IndicadorPosibleFraude)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Intercurrencia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NotificacionRechazoMotivo)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.Ocasion)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.PatologiaTrazadora)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PresentacionDenuncianteCuil).HasColumnName("PresentacionDenuncianteCUIL");
    //        entity.Property(e => e.PresentacionDenuncianteFirma).HasColumnType("image");
    //        entity.Property(e => e.PresentacionDenuncianteNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.PresentacionFormulario).HasColumnType("image");
    //        entity.Property(e => e.Recalificacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Roam)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ROAM");
    //        entity.Property(e => e.Roamanio).HasColumnName("ROAMAnio");
    //        entity.Property(e => e.Roaminterno).HasColumnName("ROAMInterno");
    //        entity.Property(e => e.Roamnumero).HasColumnName("ROAMNumero");
    //        entity.Property(e => e.SecuelasIncapacitantes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SiniestroCodigo)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.TareaHabitual)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoAccidente)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.TomaConocimientoOrigen)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.TransitoriedadCeseMotivo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TratamientoPendiente)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<DenunciaSiniestroPractica>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoSiniestroPractica");

    //        entity.ToTable("DenunciaSiniestroPractica");

    //        entity.Property(e => e.AutorizacionComentario)
    //            .HasMaxLength(101)
    //            .IsFixedLength();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(101)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
    //    });

    //    modelBuilder.Entity<Denuncium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoDenuncia");

    //        entity.Property(e => e.AfiCodLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiCuil).HasColumnName("AfiCUIL");
    //        entity.Property(e => e.AfiDocTipo)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiDomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiEstadoCivil)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiObraSocial)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiSexo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfiTelefono)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.AfieMail)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(501)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpCiiu).HasColumnName("EmpCIIU");
    //        entity.Property(e => e.EmpCodLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpDomicilioCalle)
    //            .HasMaxLength(500)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpDomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstCiiu).HasColumnName("EmpEstCIIU");
    //        entity.Property(e => e.EmpEstCodLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstCuit).HasColumnName("EmpEstCUIT");
    //        entity.Property(e => e.EmpEstDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstDomicilioEntreCalle2)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstEstablecimiento)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEstTelefonos)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpEsteMail)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcCiiu).HasColumnName("EmpOcCIIU");
    //        entity.Property(e => e.EmpOcCodLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcCuit).HasColumnName("EmpOcCUIT");
    //        entity.Property(e => e.EmpOcDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcDomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcEstablecimiento)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcSubContrato)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOcTelefonos)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpOceMail)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpTelefonos)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpeMail)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.OrigenIngreso)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
    //        entity.Property(e => e.SiniestroTipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.TrasladoTipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<DinerariaCabecera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoDinerariaCabecera");

    //        entity.ToTable("DinerariaCabecera");

    //        entity.HasIndex(e => e.SiniestroNumero, "PorSiniestroNumero");

    //        entity.Property(e => e.CodigoSrt).HasColumnName("CodigoSRT");
    //        entity.Property(e => e.SiniestroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<DinerariaNovedad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoDinerariaNovedad");

    //        entity.ToTable("DinerariaNovedad");

    //        entity.HasIndex(e => e.DinerariaCabeceraInterno, "PorDinerariaCabeceraInterno");

    //        entity.Property(e => e.BajaMotivo)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.ExpedienteNumero)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPedidoDocumentacionDh).HasColumnName("FechaPedidoDocumentacionDH");
    //        entity.Property(e => e.IncapacidadGrado)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.IncapacidadPorcentaje).HasColumnType("decimal(5, 2)");
    //        entity.Property(e => e.IncapacidadPreexistente).HasColumnType("decimal(5, 2)");
    //        entity.Property(e => e.MontoAdicional).HasColumnType("decimal(18, 2)");
    //        entity.Property(e => e.MontoAjustes).HasColumnType("decimal(18, 2)");
    //        entity.Property(e => e.MontoCapital).HasColumnType("decimal(18, 2)");
    //        entity.Property(e => e.MontoCompensacion).HasColumnType("decimal(18, 2)");
    //        entity.Property(e => e.MontoIntereses).HasColumnType("decimal(18, 2)");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.OrganismoInterviniente)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoPrestacion)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoResponsabilidad)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<EmpleadorCuentaCorriente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoEmpleadorCuentaCorriente");

    //        entity.ToTable("EmpleadorCuentaCorriente");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DeterminativaAtransferir).HasColumnName("DeterminativaATransferir");
    //        entity.Property(e => e.DeterminativaTotRemImpo).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.Sac).HasColumnName("SAC");
    //        entity.Property(e => e.TransferenciaImporte).HasColumnType("decimal(14, 2)");
    //    });

    //    modelBuilder.Entity<EmpleadorCuentaCorriente2>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoEmpleadorCuentaCorriente2");

    //        entity.ToTable("EmpleadorCuentaCorriente2");

    //        entity.Property(e => e.Adicionales).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DeterminativaAlicuota).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.DeterminativaCuotaFija).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.DeterminativaPagoTotal).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.DeterminativaTotRemImpo).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.DiasTrabajados).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.HsExtras).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.NoRemunerativo).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.Premios).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.RemImporte).HasColumnType("decimal(14, 4)");
    //        entity.Property(e => e.RemuneracionR).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.RemuneracionTotal).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.Sac)
    //            .HasColumnType("decimal(14, 4)")
    //            .HasColumnName("SAC");
    //        entity.Property(e => e.Sueldo).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.TransferenciaImporte).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.VacacionesAdelanto).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ZonaDesfavorable).HasColumnType("decimal(14, 2)");
    //    });

    //    modelBuilder.Entity<EmpleadorCuentaCorrienteCompletum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("EmpCtaCom_PorInterno");

    //        entity.HasIndex(e => new { e.Cuit, e.Periodo, e.ObligacionSecuencia }, "EmpCtaCom_PorCuitPeriodo").IsUnique();

    //        entity.HasIndex(e => e.IdArchivo, "EmpCtaCom_PorIdArchivo");

    //        entity.HasIndex(e => e.PresuntaInterno, "EmpCtaCom_PorPresuntaInterno");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Sac).HasColumnName("SAC");
    //    });

    //    modelBuilder.Entity<EmpleadorCuentaCorrientePresuntum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("EmpCtaPres_PorInterno");

    //        entity.HasIndex(e => new { e.Cuit, e.Periodo }, "EmpCtaPres_PorCUITPeriodo").IsUnique();

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DeterminativaAtransferir).HasColumnName("DeterminativaATransferir");
    //        entity.Property(e => e.Sac).HasColumnName("SAC");
    //    });

    //    modelBuilder.Entity<EmpleadorTrabajadore>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("EmpTra_x_Interno");

    //        entity.HasIndex(e => e.Cuil, "EmpTra_x_CUIL");

    //        entity.HasIndex(e => e.Cuit, "EmpTra_x_CUIT");

    //        entity.HasIndex(e => new { e.Cuit, e.Cuil, e.Periodo, e.OrigenTipo }, "EmpTra_x_CUIT_CUIL_Periodo_Origen").IsUnique();

    //        entity.HasIndex(e => new { e.OrigenTipo, e.OrigenInterno }, "EmpTra_x_Origen").IsUnique();

    //        entity.HasIndex(e => e.Periodo, "EmpTra_x_Periodo");

    //        entity.Property(e => e.AltaFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.OrigenTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<EnfermedadReclamadum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("EnfRec_PorInterno");

    //        entity.HasIndex(e => e.Codigo, "EnfRec_PorCodigo").IsUnique();

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ExamenesPeriodico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("ExaPer_PorInterno");

    //        entity.HasIndex(e => e.FormulariosRarinterno, "ExaPer_PorFormulariosRARInterno");

    //        entity.HasIndex(e => e.RefPrestadorInterno, "ExaPer_PorRefPrestadorInterno");

    //        entity.Property(e => e.Creacion).HasColumnType("datetime");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FormulariosRarinterno).HasColumnName("FormulariosRARInterno");
    //    });

    //    modelBuilder.Entity<ExamenesPeriodicosTrabajadore>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("ExaPerTra_PorInterno");

    //        entity.HasIndex(e => e.AgenteCodigo, "ExaPerTra_PorAgenteCodigo");

    //        entity.HasIndex(e => e.ExamenesPeriodicosInterno, "ExaPerTra_PorExamenesPeriodicosInterno");

    //        entity.HasIndex(e => e.Operador, "ExaPerTra_PorOperador");

    //        entity.Property(e => e.Accion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Finalizacion).HasColumnType("datetime");
    //        entity.Property(e => e.Ingreso).HasColumnType("datetime");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(1023)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Sector)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ExamenesPeriodicosTrabajadoresAdjunto>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("ExaPerTraAdj_PorInterno");

    //        entity.HasIndex(e => e.ExamenesPeriodicosInterno, "ExaPerTraAdj_PorExamenesPeriodicosInterno");

    //        entity.HasIndex(e => e.ExamenesPeriodicosTrabajadoresInterno, "ExaPerTraAdj_PorExamenesPeriodicosTrabajadoresInterno");

    //        entity.Property(e => e.Adjunto)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ExamenesPeriodicosTrabajadoresExamene>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("ExaPerTraExa_PorInterno");

    //        entity.HasIndex(e => e.ExamenesPeriodicosInterno, "ExaPerTraExa_PorExamenesPeriodicosInterno");

    //        entity.HasIndex(e => e.ExamenesPeriodicosTrabajadoresInterno, "ExaPerTraExa_PorExamenesPeriodicosTrabajadoresInterno");

    //        entity.HasIndex(e => e.RefExamenesPeriodicosTiposInterno, "ExaPerTraExa_PorRefExamenesPeriodicosTiposInterno");

    //        entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Realizacion).HasColumnType("datetime");
    //        entity.Property(e => e.Resultado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });        

    //    modelBuilder.Entity<Formularios2>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("Formularios2");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<FormulariosRar>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("FormulariosRAR");

    //        entity.Property(e => e.FechaCreacion)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.FechaPresentacion).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<FormulariosRardetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("FormulariosRARDetalle");

    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.FechaFinExposicion).HasColumnType("datetime");
    //        entity.Property(e => e.FechaIngreso).HasColumnType("datetime");
    //        entity.Property(e => e.FechaInicioExposicion).HasColumnType("datetime");
    //        entity.Property(e => e.FechaUltimoExamenMedico).HasColumnType("datetime");
    //        entity.Property(e => e.InternoFormulariosRar).HasColumnName("InternoFormulariosRAR");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SectorTarea)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<FormulariosRardetalleAgente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("FormulariosRARDetalleAgentes");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.InternoFormulariosRardetalle).HasColumnName("InternoFormulariosRARDetalle");
    //    });

    //    modelBuilder.Entity<GestionCabecera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoGestionCabecera");

    //        entity.ToTable("GestionCabecera");

    //        entity.HasIndex(e => new { e.IdCotizacion, e.Interno }, "GesCab_x_IdCotizacion").IsUnique();

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IdCotizacion).HasDefaultValue(0);
    //        entity.Property(e => e.Origen)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoOperacion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<GestionMovimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoGestionMovimientos");

    //        entity.ToTable("GestionMovimiento");

    //        entity.Property(e => e.Caracteristica)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<GestionMovimientoImagen>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoGestionMovimientoImagen");

    //        entity.ToTable("GestionMovimientoImagen");

    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.Imagen).HasColumnType("image");
    //        entity.Property(e => e.Referencia)
    //            .HasMaxLength(500)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<GregarTrabajadore>(entity =>
    //    {
    //        entity.HasNoKey();

    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.DocTipo)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Sexo)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<InteresesEmpleadoresVencimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("IntEmpVen_PorInterno");

    //        entity.HasIndex(e => e.Periodo, "IntEmpVen_PorPeriodo").IsUnique();

    //        entity.HasIndex(e => e.Vencimiento0a3, "IntEmpVen_PorVencimiento0a3");
    //    });

    //    modelBuilder.Entity<InvestigacionAt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("InvAT_PorInterno");

    //        entity.ToTable("InvestigacionAT");

    //        entity.HasIndex(e => e.DenunciaInterno, "InvAT_PorDenunciaInterno");

    //        entity.HasIndex(e => e.Estado, "InvAT_PorEstado");

    //        entity.HasIndex(e => e.SiniestroNumero, "InvAT_PorSiniestroNumero");

    //        entity.Property(e => e.AccDatAgenteCausante)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AccDatDescripcion)
    //            .HasMaxLength(3000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AccDatFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.AccDatHechosNecesarios)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AccDatTareasHabituales)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AccDatTareasRealizaba)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmplCiiu).HasColumnName("EmplCIIU");
    //        entity.Property(e => e.EmplCiudad)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmplCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("EmplCPA");
    //        entity.Property(e => e.EmplCuit).HasColumnName("EmplCUIT");
    //        entity.Property(e => e.EmplDomicilioCalleNumero)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmplGrupoFiscalizacionCodigo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmplGrupoFiscalizacionDescripcion)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmplProvinciaDgi).HasColumnName("EmplProvinciaDGI");
    //        entity.Property(e => e.EmplProvinciaNombre)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmplRazonSocial)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmplTelefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Mayor100Km)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurCiiu).HasColumnName("OcurCIIU");
    //        entity.Property(e => e.OcurCiudad)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurCodLocalidadSrt)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .HasColumnName("OcurCodLocalidadSRT");
    //        entity.Property(e => e.OcurCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("OcurCPA");
    //        entity.Property(e => e.OcurCuit).HasColumnName("OcurCUIT");
    //        entity.Property(e => e.OcurDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurDomicilioPiso)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurEstabTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OcurGrupoFiscalizacionCodigo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OcurGrupoFiscalizacionDescripcion)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurLugarDescripcion)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurOtrosDatos)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurPartido)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurProvinciaDgi).HasColumnName("OcurProvinciaDGI");
    //        entity.Property(e => e.OcurProvinciaNombre)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurRazonSocial)
    //            .HasMaxLength(80)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OcurTelefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespApeNom)
    //            .HasMaxLength(35)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespColegio)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespMatriculaNumero)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespMatriculaRuguNumero)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespMatriculaRuthNumero)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RespTitulo)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Roamanio).HasColumnName("ROAMAnio");
    //        entity.Property(e => e.Roamnumero).HasColumnName("ROAMNumero");
    //        entity.Property(e => e.TrabApeNom)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabCiudad)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("TrabCPA");
    //        entity.Property(e => e.TrabCuil).HasColumnName("TrabCUIL");
    //        entity.Property(e => e.TrabDomicilioCalleNumero)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabNacionalidadDescripcion)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabProvinciaDgi).HasColumnName("TrabProvinciaDGI");
    //        entity.Property(e => e.TrabProvinciaNombre)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabPuestoActualAntiguedadUnidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TrabPuestoActualCiuo88).HasColumnName("TrabPuestoActualCIUO88");
    //        entity.Property(e => e.TrabPuestoActualDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabSexo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TrabTelefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<InvestigacionAtcausa>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("InvATCau_PorInterno");

    //        entity.ToTable("InvestigacionATCausas");

    //        entity.HasIndex(e => e.InvestigacionAtinterno, "InvATCau_PorInvestigacionATInterno");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(7900)
    //            .IsUnicode(false);
    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //    });

    //    modelBuilder.Entity<InvestigacionAtcomplementario>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("InvATCom_PorInterno");

    //        entity.ToTable("InvestigacionATComplementarios");

    //        entity.HasIndex(e => e.InvestigacionAtinterno, "InvATCom_PorInvestigacionATInterno");

    //        entity.Property(e => e.ApeNom)
    //            .HasMaxLength(35)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //        entity.Property(e => e.LesionTipo)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Roamanio).HasColumnName("ROAMAnio");
    //        entity.Property(e => e.Roamnumero).HasColumnName("ROAMNumero");
    //    });

    //    modelBuilder.Entity<InvestigacionAtentrevista>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("InvATEnt_PorInterno");

    //        entity.ToTable("InvestigacionATEntrevistas");

    //        entity.HasIndex(e => e.InvestigacionAtinterno, "InvATEnt_PorInvestigacionATInterno");

    //        entity.Property(e => e.ApeNom)
    //            .HasMaxLength(35)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cargo)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<InvestigacionAtmedida>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("InvATMed_PorInterno");

    //        entity.ToTable("InvestigacionATMedidas");

    //        entity.HasIndex(e => e.InvestigacionAtcausasInterno, "InvATMed_PorInvestigacionATCausasInterno");

    //        entity.HasIndex(e => e.InvestigacionAtinterno, "InvATMed_PorInvestigacionATInterno");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(7900)
    //            .IsUnicode(false);
    //        entity.Property(e => e.InvestigacionAtcausasInterno).HasColumnName("InvestigacionATCausasInterno");
    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //    });

    //    modelBuilder.Entity<InvestigacionAtsegimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("InvATSeg_PorInterno");

    //        entity.ToTable("InvestigacionATSegimientos");

    //        entity.HasIndex(e => e.InvestigacionAtinterno, "InvATSeg_PorInvestigacionATInterno");

    //        entity.HasIndex(e => e.InvestigacionAtmedidasInterno, "InvATSeg_PorInvestigacionATMedidasInterno");

    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //        entity.Property(e => e.InvestigacionAtmedidasInterno).HasColumnName("InvestigacionATMedidasInterno");
    //    });

    //    modelBuilder.Entity<Juzgado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Juz_PorInterno");

    //        entity.HasIndex(e => e.Codigo, "Juz_PorCodigo").IsUnique();

    //        entity.Property(e => e.Circunscripcion)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Fuero)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Modulo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Mod_PorInterno");

    //        entity.HasIndex(e => e.SistemaInterno, "Mod_PorSistemaInterno");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Notificacione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Not_PorInterno");

    //        entity.HasIndex(e => e.ModuloInterno, "Not_PorModuloInterno");

    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Titulo)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ObjetoReclamo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("ObjRec_PorInterno");

    //        entity.ToTable("ObjetoReclamo");

    //        entity.HasIndex(e => e.Codigo, "ObjRec_PorCodigo").IsUnique();

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Pesecaratula>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESECar_PorInterno");

    //        entity.ToTable("PESECaratula");

    //        entity.HasIndex(e => e.EmpleadorCuit, "PESECar_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.EmpleadorPolizaNumero, "PESECar_PorEmpleadorPolizaNumero");

    //        entity.HasIndex(e => e.MuestraNumero, "PESECar_PorMuestraNumero");

    //        entity.Property(e => e.AlertaIgeempleador).HasColumnName("AlertaIGEEmpleador");
    //        entity.Property(e => e.AlertaIgesrt).HasColumnName("AlertaIGESRT");
    //        entity.Property(e => e.AlertaNotificacionSrt).HasColumnName("AlertaNotificacionSRT");
    //        entity.Property(e => e.AlertaPrs).HasColumnName("AlertaPRS");
    //        entity.Property(e => e.AlertaPrssrt).HasColumnName("AlertaPRSSRT");
    //        entity.Property(e => e.EmpleadorCorreo)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorTelefono)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ExclusionObservaciones)
    //            .HasMaxLength(3000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NotificacionMuestraSrt).HasColumnName("NotificacionMuestraSRT");
    //    });

    //    modelBuilder.Entity<PesedenunciasIncumplimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESEDenInc_PorInterno");

    //        entity.ToTable("PESEDenunciasIncumplimientos");

    //        entity.HasIndex(e => e.ContratoNumero, "PESEDenInc_PorContratoNumero");

    //        entity.HasIndex(e => e.DenunciaMotivoCodigo, "PESEDenInc_PorDenunciaMotivoCodigo");

    //        entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEDenInc_PorEstablecimientoEmpresaCodigo");

    //        entity.HasIndex(e => e.NotificacionArtfecha, "PESEDenInc_PorNotificacionARTFecha");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "PESEDenInc_PorPESECaratulaInterno");

    //        entity.HasIndex(e => e.RegularizacionFecha, "PESEDenInc_PorRegularizacionFecha");

    //        entity.HasIndex(e => e.VerificacionFecha, "PESEDenInc_PorVerificacionFecha");

    //        entity.Property(e => e.DenunciaMotivoCodigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NotificacionArtfecha).HasColumnName("NotificacionARTFecha");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(3000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //    });

    //    modelBuilder.Entity<Peseigeestablecimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESEIGEEst_PorInterno");

    //        entity.ToTable("PESEIGEEstablecimiento");

    //        entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEIGEEst_PorEstablecimientoEmpresaCodigo");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "PESEIGEEst_PorPESECaratulaInterno");

    //        entity.HasIndex(e => e.Peseigeinterno, "PESEIGEEst_PorPESEIGEInterno");

    //        entity.Property(e => e.At10diasMenos).HasColumnName("AT10DiasMenos");
    //        entity.Property(e => e.At11diasMas).HasColumnName("AT11DiasMas");
    //        entity.Property(e => e.AtsecuelasIncapacitantes).HasColumnName("ATSecuelasIncapacitantes");
    //        entity.Property(e => e.Eptotal).HasColumnName("EPTotal");
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //        entity.Property(e => e.Peseigeinterno).HasColumnName("PESEIGEInterno");
    //    });

    //    modelBuilder.Entity<PeseinformeGeneralEmpleador>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESEIGE_PorInterno");

    //        entity.ToTable("PESEInformeGeneralEmpleador");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "PESEIGE_PorPESECaratulaInterno");

    //        entity.HasIndex(e => e.Igeestado, "PESEIGE_PorPESEIGEEstado");

    //        entity.HasIndex(e => e.Igenumero, "PESEIGE_PorPESEIGENumero");

    //        entity.HasIndex(e => e.MuestraNumero, "PESEIGE_PorPESEMuestraNumero");

    //        entity.HasIndex(e => e.MuestraPeriodoDesde, "PESEIGE_PorPESEMuestraPeriodoDesde");

    //        entity.Property(e => e.Igeestado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("IGEEstado");
    //        entity.Property(e => e.Igenumero).HasColumnName("IGENumero");
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //    });

    //    modelBuilder.Entity<PeseplanReduccionSiniestralidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESEPRS_PorInterno");

    //        entity.ToTable("PESEPlanReduccionSiniestralidad");

    //        entity.HasIndex(e => e.AgenteMaterialCausante, "PESEPRS_PorAgenteMaterialCausante");

    //        entity.HasIndex(e => e.EmpleadorFechaComprometida, "PESEPRS_PorEmpleadorFechaComprometida");

    //        entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEPRS_PorEstablecimientoEmpresaCodigo");

    //        entity.HasIndex(e => e.FormaOcurrenciaDiagnostico, "PESEPRS_PorFormaOcurrenciaDiagnostico");

    //        entity.HasIndex(e => e.MedidaPreventivaClasificacion, "PESEPRS_PorMedidaPreventivaClasificacion");

    //        entity.HasIndex(e => e.MedidaPreventivaNumero, "PESEPRS_PorMedidaPreventivaNumero");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "PESEPRS_PorPESECaratulaInterno");

    //        entity.HasIndex(e => e.Prsnumero, "PESEPRS_PorPRSNumero");

    //        entity.HasIndex(e => e.PrssuscripcionFecha, "PESEPRS_PorPRSSuscripcionFecha");

    //        entity.HasIndex(e => e.Prstipo, "PESEPRS_PorPRSTipo");

    //        entity.HasIndex(e => e.VerificacionArtfecha, "PESEPRS_PorVerificacionARTFecha");

    //        entity.Property(e => e.MedidaPreventivaDescripcion)
    //            .HasMaxLength(1500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //        entity.Property(e => e.Prsnumero).HasColumnName("PRSNumero");
    //        entity.Property(e => e.PrssuscripcionFecha).HasColumnName("PRSSuscripcionFecha");
    //        entity.Property(e => e.Prstipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("PRSTipo");
    //        entity.Property(e => e.VerificacionArtfecha).HasColumnName("VerificacionARTFecha");
    //    });

    //    modelBuilder.Entity<PeseplanVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESEPlaVis_PorInterno");

    //        entity.ToTable("PESEPlanVisitas");

    //        entity.HasIndex(e => e.ContratoNumero, "PESEPlaVis_PorContratoNumero");

    //        entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEPlaVis_PorEstablecimientoEmpresaCodigo");

    //        entity.HasIndex(e => e.MedidaPreventivaNumero, "PESEPlaVis_PorMedidaPreventivaNumero");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "PESEPlaVis_PorPESECaratulaInterno");

    //        entity.HasIndex(e => e.VisitaFecha, "PESEPlaVis_PorVisitaFecha");

    //        entity.HasIndex(e => e.VisitaMotivo, "PESEPlaVis_PorVisitaMotivo");

    //        entity.HasIndex(e => e.VisitaNumero, "PESEPlaVis_PorVisitaNumero");

    //        entity.HasIndex(e => e.VisitaResultado, "PESEPlaVis_PorVisitaResultado");

    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //    });

    //    modelBuilder.Entity<PeseseguimientoPr>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PESESegPRS_PorInterno");

    //        entity.ToTable("PESESeguimientoPRS");

    //        entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESESegPRS_PorEstablecimientoEmpresaCodigo");

    //        entity.HasIndex(e => e.MedidaPreventivaCumplimiento, "PESESegPRS_PorMedidaPreventivaCumplimiento");

    //        entity.HasIndex(e => e.MedidaPreventivaNumero, "PESESegPRS_PorMedidaPreventivaNumero");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "PESESegPRS_PorPESECaratulaInterno");

    //        entity.HasIndex(e => e.VerificacionArtfecha, "PESESegPRS_PorVerificacionARTFecha");

    //        entity.Property(e => e.MedidaPreventivaCumplimiento)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //        entity.Property(e => e.VerificacionArtfecha).HasColumnName("VerificacionARTFecha");
    //    });

    //    modelBuilder.Entity<PolizaCabecera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoPolizaCabecera");

    //        entity.ToTable("PolizaCabecera");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.PolizaEstado)
    //            .HasMaxLength(20)
    //            .IsFixedLength();
    //        entity.Property(e => e.PolizaSpd).HasColumnName("PolizaSPD");
    //    });

    //    modelBuilder.Entity<PolizaDato>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorPolizaInterno");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.ClausulaPenal)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpleadorIlt)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("EmpleadorILT");
    //        entity.Property(e => e.EsPrestador)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FirmanteCuil).HasColumnName("FirmanteCUIL");
    //        entity.Property(e => e.FirmanteCuit).HasColumnName("FirmanteCUIT");
    //        entity.Property(e => e.FirmanteNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.FirmanteRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.NivelCumplimiento)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.OrganizadorCuit).HasColumnName("OrganizadorCUIT");
    //        entity.Property(e => e.OrganizadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.PromotorCuit).HasColumnName("PromotorCUIT");
    //        entity.Property(e => e.PromotorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Spdestado)
    //            .HasMaxLength(20)
    //            .IsFixedLength()
    //            .HasColumnName("SPDEstado");
    //    });

    //    modelBuilder.Entity<PosiblesVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PosVis_PorInterno");

    //        entity.Property(e => e.AsignadaFecha).HasColumnType("datetime");
    //        entity.Property(e => e.Cuitempresa).HasColumnName("CUITEmpresa");
    //        entity.Property(e => e.CumplimientoItem)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DesdeFecha).HasColumnType("datetime");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoFecha).HasColumnType("datetime");
    //        entity.Property(e => e.FormOriginalFecha).HasColumnType("datetime");
    //        entity.Property(e => e.HastaFecha).HasColumnType("datetime");
    //        entity.Property(e => e.InformeFecha).HasColumnType("datetime");
    //        entity.Property(e => e.InformeIncumplimientoItemEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.InformeIncumplimientoItemFecha).HasColumnType("datetime");
    //        entity.Property(e => e.InformeNoRealizadaEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.InformeNoRealizadaFecha).HasColumnType("datetime");
    //        entity.Property(e => e.InfromeEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Origen)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RealizadaFecha).HasColumnType("datetime");
    //        entity.Property(e => e.RegularizEmplFecha).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<Pregunta>(entity =>
    //    {
    //        entity.HasKey(e => e.PreguntasId);

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Respuesta)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<Presentacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Present_PorInterno");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaHoraGeneracion).HasColumnType("datetime");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ProvCajaMovimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvCajaMovimiento");

    //        entity.Property(e => e.FechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ReferenteDatosCuit).HasColumnName("ReferenteDatosCUIT");
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ProvCajaProceso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvCajaProceso");

    //        entity.Property(e => e.FechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ProvCajaProcesoPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvCajaProcesoPago");

    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ProvComprobante>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvComprobante");

    //        entity.Property(e => e.Cae).HasColumnName("CAE");
    //        entity.Property(e => e.CaevencimientoFecha).HasColumnName("CAEVencimientoFecha");
    //        entity.Property(e => e.CodigoAfip).HasColumnName("CodigoAFIP");
    //        entity.Property(e => e.EsMiPyMe).HasColumnName("EsMiPyME");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Letra)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ProvComprobanteDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvComprobanteDetalle");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ImporteIva).HasColumnName("ImporteIVA");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ProvComprobatePorProvOrdenPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvComprobatePorProvOrdenPago");

    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ProvCtaCteEntidadFinanciera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvCtaCteEntidadFinanciera");

    //        entity.Property(e => e.Cbu)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CBU");
    //        entity.Property(e => e.DestinoTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OrigenTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ProvCtaCteProveedor>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvCtaCteProveedor");
    //    });

    //    modelBuilder.Entity<ProvOrdenPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvOrdenPago");

    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ProvOrdenPagoDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProvOrdenPagoDetalle");

    //        entity.Property(e => e.Numero)
    //            .HasMaxLength(22)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ProvRetencione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ProveedorCuentaCorriente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ProveedorCuentaCorriente");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Imagen).HasColumnType("image");
    //        entity.Property(e => e.Letra)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoMov)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ReclamoConsultaContacto>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ReclamoConsultaContacto");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ReclamoConsultaContactoDomicilio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ReclamoConsultaContactoDomicilio");

    //        entity.Property(e => e.Direccion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ReclamoConsultaDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ReclamoConsultaDetalle", tb =>
    //            {
    //                tb.HasTrigger("NotificacionAlUsuario");
    //                tb.HasTrigger("email");
    //            });

    //        entity.Property(e => e.Asunto)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuerpo)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CuerpoHtml)
    //            .HasMaxLength(6000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Ingreso).HasColumnType("datetime");
    //        entity.Property(e => e.Movimiento)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Revision).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<ReclamoConsultaMedio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ReclamoConsultaMedio");

    //        entity.Property(e => e.Direccion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ReclamoConsultaResponder>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("ReclamoConsultaResponder");
    //    });

    //    modelBuilder.Entity<ReclamoConsultum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Apertura).HasColumnType("datetime");
    //        entity.Property(e => e.Cierre).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<RefAgenteCausante>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefAgenteCausante");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.AgenteCausante)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AgenteTipo)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefAgenteMaterialAsociado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefAgenteMaterialAsociado");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.AgenteMaterialAsociado)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCcmmadjuntosTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefCCMMAdjTip_PorInterno");

    //        entity.ToTable("RefCCMMAdjuntosTipos");

    //        entity.HasIndex(e => new { e.MotivoCodigo, e.MotivoSecuencia }, "RefCCMMAdjTip_PorMotivoCodigo").IsUnique();

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCcmmmotivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefCCMMMot_PorInterno");

    //        entity.ToTable("RefCCMMMotivos");

    //        entity.HasIndex(e => e.Codigo, "RefCCMMMot_PorCodigo").IsUnique();

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCcmmtipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefCCMMTip_PorInterno");

    //        entity.ToTable("RefCCMMTipos");

    //        entity.HasIndex(e => e.Codigo, "RefCCMMTip_PorCodigo").IsUnique();

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCiiu>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoRefCIIU");

    //        entity.ToTable("RefCIIU");

    //        entity.HasIndex(e => e.Ciiurev2, "PorCIIURev2");

    //        entity.HasIndex(e => e.CiiuRev4, "PorCIIURev4");

    //        entity.Property(e => e.Ciiurev2).HasColumnName("CIIURev2");
    //        entity.Property(e => e.DescripcionEquivalencia4).HasMaxLength(1000);
    //        entity.Property(e => e.DescripcionRev2)
    //            .HasMaxLength(128)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DescripcionRev4)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCiiu2>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefCIIU2_PorInterno");

    //        entity.ToTable("RefCIIU2");

    //        entity.HasIndex(e => e.Codigo, "RefCIIU2_PorCodigo").IsUnique();

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCiiu4>(entity =>
    //    {
    //        entity.HasKey(e => e.CiiuRev4);

    //        entity.ToTable("RefCIIU4");

    //        entity.Property(e => e.CiiuRev4).ValueGeneratedNever();
    //        entity.Property(e => e.Descripcion2)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion4)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCiiuunDigito>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefCIIU1D_Por_Interno");

    //        entity.ToTable("RefCIIUUnDigito");

    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefContratosTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefConTip_PorInterno");

    //        entity.HasIndex(e => e.Codigo, "RefConTip_PorCodigo");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefCronogramaVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefCroVis_PorInterno");

    //        entity.Property(e => e.Ciiuv3).HasColumnName("CIIUv3");
    //    });

    //    modelBuilder.Entity<RefDenunciaImagenTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefDenunciaImagenTipo");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefDenunciaNotificacionTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefDenunciaNotificacionTipo");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefDepartamento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoRefDepartamento");

    //        entity.ToTable("RefDepartamento");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoDepartamento");

    //        entity.Property(e => e.Categoria)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Denominacion)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProvinciaCodigo)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProvinciaNombre)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefDiagnostico>(entity =>
    //    {
    //        entity.HasKey(e => e.Cie10);

    //        entity.ToTable("RefDiagnostico");

    //        entity.Property(e => e.Cie10)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("CIE10");
    //        entity.Property(e => e.Diagnostico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });



    //    modelBuilder.Entity<RefEmpleadorRegimene>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefEmpReg_PorInterno");

    //        entity.HasIndex(e => e.Cuit, "RefEmpReg_PorCUIT");

    //        entity.HasIndex(e => e.TipoRegimen, "RefEmpReg_PorTipoRegimen");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.TipoRegimen)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefEspecialidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefEsp_x_Interno");

    //        entity.ToTable("RefEspecialidad");

    //        entity.HasIndex(e => e.Especialidad, "RefEsp_x_Especialidad");

    //        entity.Property(e => e.Especialidad)
    //            .HasMaxLength(64)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefEspecialidad202411201254>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK_RefEspecialidad");

    //        entity.ToTable("RefEspecialidad_202411201254");

    //        entity.Property(e => e.Especialidad)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefEstablecimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK_Establecimiento");

    //        entity.ToTable("RefEstablecimiento", tb =>
    //            {
    //                tb.HasTrigger("RefEstablecimiento_Insert");
    //                tb.HasTrigger("RefEstablecimiento_Update");
    //            });

    //        entity.HasIndex(e => new { e.Cuit, e.NroSucursal }, "PorCUITEstablecimiento");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Ciiu2).HasColumnName("CIIU2");
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Cp).HasColumnName("CP");
    //        entity.Property(e => e.Cpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("CPA");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstadoAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoSituacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtlocalidadInterno).HasColumnName("SRTLocalidadInterno");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Vinculado)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefEstadoCivil>(entity =>
    //    {
    //        entity.HasKey(e => e.Codigo);

    //        entity.ToTable("RefEstadoCivil");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoCivil)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefEvolucionFfep>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefEFFEP_PorInterno");

    //        entity.ToTable("RefEvolucionFFEP");

    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Regimen)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefExamenesPeriodicosTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefExaPerTip_PorInterno");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefInvAtagenteCausante>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefInvATAgeCau_PorInterno");

    //        entity.ToTable("RefInvATAgenteCausante");

    //        entity.HasIndex(e => e.Codigo, "RefInvATAgeCau_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefInvATAgeCau_PorDescripcion");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefInvAtformaAccidente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefInvATForAcc_PorInterno");

    //        entity.ToTable("RefInvATFormaAccidente");

    //        entity.HasIndex(e => e.Codigo, "RefInvATForAcc_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefInvATForAcc_PorDescripcion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefInvAtnaturalezaLesion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefInvATNatLes_PorInterno");

    //        entity.ToTable("RefInvATNaturalezaLesion");

    //        entity.HasIndex(e => e.Codigo, "RefInvATNatLes_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefInvATNatLes_PorDescripcion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefInvAtzonaCuerpoAfectadum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefInvATZCA_PorInterno");

    //        entity.ToTable("RefInvATZonaCuerpoAfectada");

    //        entity.HasIndex(e => e.Codigo, "RefInvATZCA_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefInvATZCA_PorDescripcion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefLocalidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefLocalidad");

    //        entity.Property(e => e.LitProvincia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NombreCompleto)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefLocalidad2>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefLocalidad2");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.LitProvincia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NombreCompleto)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefNaturalezaLesion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefNaturalezaLesion");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.NaturalezaLesion)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefNomenclador>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Nom_X_Interno");

    //        entity.ToTable("RefNomenclador");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoGastos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoHonorarios)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefNomenclador2>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefNomenclador2");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoGastos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoHonorarios)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefNominaTrabajadore>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefNomTra_PorInterno");

    //        entity.HasIndex(e => e.EmpleadorCuit, "RefNomTra_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.EstablecimientoNumero, "RefNomTra_PorEstablecimientoNumero");

    //        entity.HasIndex(e => e.TrabajadorCuil, "RefNomTra_PorTrabajadorCUIL");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.TrabajadorCuil).HasColumnName("TrabajadorCUIL");
    //        entity.Property(e => e.TrabajoCategoria)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabajoEsencial)
    //            .HasMaxLength(7)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabajoHorario)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabajoModalidad)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabajoTarea)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefObraSocial>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoRefObraSocial");

    //        entity.ToTable("RefObraSocial");

    //        entity.HasIndex(e => e.Rnos, "PorCodigoObraSocial");

    //        entity.Property(e => e.Cp)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("cp");
    //        entity.Property(e => e.Denominacion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("denominacion");
    //        entity.Property(e => e.Domicilio)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("domicilio");
    //        entity.Property(e => e.EMail)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("e_mail");
    //        entity.Property(e => e.Localidad)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("localidad");
    //        entity.Property(e => e.Organismo)
    //            .HasMaxLength(6)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("organismo");
    //        entity.Property(e => e.OtrosTelefonos)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("otros_telefonos");
    //        entity.Property(e => e.Provincia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("provincia");
    //        entity.Property(e => e.Rnos).HasColumnName("rnos");
    //        entity.Property(e => e.Sigla)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("sigla");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("telefono");
    //        entity.Property(e => e.Web)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("web");
    //    });

    //    modelBuilder.Entity<RefObrasTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefObrTip_PorInterno");

    //        entity.HasIndex(e => e.Codigo, "RefObrTip_PorCodigo");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPai>(entity =>
    //    {
    //        entity.HasKey(e => e.Codigo);

    //        entity.Property(e => e.Codigo).ValueGeneratedNever();
    //        entity.Property(e => e.Denominacion)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Pais)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestador>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoPrestador");

    //        entity.ToTable("RefPrestador");

    //        entity.HasIndex(e => e.Cuit, "PorCUITPrestador");

    //        entity.Property(e => e.CertificadoSss).HasColumnName("CertificadoSSS");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.NombreFantasia)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefPrestador202203171719>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestador_202203171719");

    //        entity.Property(e => e.CertificadoSss).HasColumnName("CertificadoSSS");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.NombreFantasia)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoPrestadorEspecialidad");

    //        entity.ToTable("RefPrestadorEspecialidad");

    //        entity.HasIndex(e => new { e.EspecialidadInterno, e.PrestadorInterno }, "PorEspecialidadPrestador").IsUnique();

    //        entity.HasIndex(e => new { e.PrestadorInterno, e.EspecialidadInterno }, "PorPrestadorEspecialidad").IsUnique();

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno118>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_118");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno119>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_119");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno163>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_163");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno39>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_39");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno90>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_90");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno92>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_92");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorEspecialidadPrestadorInterno98>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("RefPrestadorEspecialidad_PrestadorInterno_98");

    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefPrestadorLocacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefPreLoc_PorInterno");

    //        entity.ToTable("RefPrestadorLocacion");
    //    });

    //    modelBuilder.Entity<RefPreventor>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoPreventor");

    //        entity.ToTable("RefPreventor");

    //        entity.HasIndex(e => e.Cuit, "PorCUITPreventor").IsUnique();

    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EsCapitadora)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefPreventorCapitadora>(entity =>
    //    {
    //        entity.HasKey(e => e.InternoPc).HasName("PorInternoRefCapitadoraPrevent");

    //        entity.ToTable("RefPreventorCapitadora");

    //        entity.HasIndex(e => new { e.Capitadora, e.Preventor }, "PorCapitadora");

    //        entity.HasIndex(e => e.Preventor, "PorPreventor");

    //        entity.Property(e => e.InternoPc).HasColumnName("InternoPC");
    //    });

    //    modelBuilder.Entity<RefPreventorZona>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoPreventorZona");

    //        entity.ToTable("RefPreventorZona");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefProvCaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProvCaja");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvConcepto>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PorcentajeIva).HasColumnName("PorcentajeIVA");
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefProvEntidadFinanciera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProvEntidadFinanciera");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvFormaPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProvFormaPago");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvMonedum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvMovimientosTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvSituacionIva>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProvSituacionIVA");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvTiposRetencion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProvTiposRetencion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProveedor>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProveedor");

    //        entity.Property(e => e.Cbu)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CBU");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefProvSituacionIva).HasColumnName("RefProvSituacionIVA");
    //    });

    //    modelBuilder.Entity<RefProveedorRubro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProveedorRubro");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProveedorRubroTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProveedorRubroTipo");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefProvinciaDepartamento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefProvinciaDepartamento");

    //        entity.Property(e => e.LitProvincia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NombreCompleto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefReclamoConsultaOrigen>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaOrigen");

    //        entity.ToTable("RefReclamoConsultaOrigen");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefReclamoConsultaSector>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaSector");

    //        entity.ToTable("RefReclamoConsultaSector");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefReclamoConsultaTema>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTema");

    //        entity.ToTable("RefReclamoConsultaTema");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Destinatarios)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefReclamoConsultaTemaCategorium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTemaCategoria");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefReclamoConsultaTemaSector>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTemaSector");

    //        entity.ToTable("RefReclamoConsultaTemaSector");
    //    });

    //    modelBuilder.Entity<RefReclamoConsultaTipoTramite>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTipoTramite");

    //        entity.ToTable("RefReclamoConsultaTipoTramite");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefRelacionesLaboralesMovimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefRelLabMov_PorInterno");

    //        entity.HasIndex(e => e.Codigo, "RefRelLabMov_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefRelLabMov_PorDescripcion");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefRelacionesLaboralesSituacionesBaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefRelLabSitBaja_PorInterno");

    //        entity.ToTable("RefRelacionesLaboralesSituacionesBaja");

    //        entity.HasIndex(e => e.Codigo, "RefRelLabSitBaja_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefRelLabSitBaja_PorDescripcion");

    //        entity.HasIndex(e => e.Tipo, "RefRelLabSitBaja_PorTipo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefRoam>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RefROAM");

    //        entity.Property(e => e.Roamdetalle)
    //            .HasMaxLength(500)
    //            .IsFixedLength()
    //            .HasColumnName("ROAMDetalle");
    //    });

    //    modelBuilder.Entity<RefSector>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoRefSector");

    //        entity.ToTable("RefSector");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RefSvccmetodosDosimetrium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefSVCCMetDos_PorInterno");

    //        entity.ToTable("RefSVCCMetodosDosimetria");

    //        entity.HasIndex(e => e.Codigo, "RefSVCCMetDos_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefSVCCMetDos_PorDescripcion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(45)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefSvcctiposDosimetrium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefSVCCTipDoc_PorInterno");

    //        entity.ToTable("RefSVCCTiposDosimetria");

    //        entity.HasIndex(e => e.Codigo, "RefSVCCTipDoc_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "RefSVCCTipDoc_PorDescripcion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefVisitasIncumplimientosMotivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RefVisIncMot_PorInterno");

    //        entity.HasIndex(e => new { e.Categoria, e.Codigo }, "RefVisIncMot_PorCategoria");

    //        entity.HasIndex(e => new { e.Codigo, e.Categoria }, "RefVisIncMot_PorCodigo").IsUnique();

    //        entity.HasIndex(e => e.Descripcion, "RefVisIncMot_PorDescripcion");

    //        entity.Property(e => e.Categoria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Normativas)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefZonaCuerpoAfectadum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.ZonaCuerpoAfectada)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RefZonaPreventor>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoRefZonaPreventor");

    //        entity.ToTable("RefZonaPreventor");

    //        entity.Property(e => e.LitProvincia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NombreCompleto)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ReferenteDato>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoReferenteDatos");

    //        entity.HasIndex(e => e.RazonSocial, "PorRazonSocial");

    //        entity.HasIndex(e => e.Cuit, "RefDat_x_CUIT").IsUnique();

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtlocalidadInterno).HasColumnName("SRTLocalidadInterno");
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<ReferenteDomicilio>(entity =>
    //    {
    //        entity.HasKey(e => e.DomiciliosId);

    //        entity.ToTable("ReferenteDomicilio");

    //        entity.Property(e => e.DomiciliosId).ValueGeneratedNever();
    //        entity.Property(e => e.Calle)
    //            .HasMaxLength(51)
    //            .IsFixedLength();
    //        entity.Property(e => e.Direccion)
    //            .HasMaxLength(101)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoDomicilio)
    //            .HasMaxLength(41)
    //            .IsFixedLength();
    //        entity.Property(e => e.Localidad)
    //            .HasMaxLength(51)
    //            .IsFixedLength();
    //        entity.Property(e => e.Provincia)
    //            .HasMaxLength(31)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoDomicilio)
    //            .HasMaxLength(11)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RelacionesLaborale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("RelLab_PorInterno");

    //        entity.HasIndex(e => e.AfiprelacionesLaboralesInterno, "RelLab_PorAFIPRelacionesLaboralesInterno");

    //        entity.HasIndex(e => e.AfipArchivoInterno, "RelLab_PorAfipArchivoInterno");

    //        entity.HasIndex(e => e.SituacionBajaCodigo, "RelLab_PorBajaSituacionCodigo");

    //        entity.HasIndex(e => e.EmpleadorCuit, "RelLab_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.MovimientoCodigo, "RelLab_PorMovimientoCodigo");

    //        entity.HasIndex(e => e.MovimientoFechaHora, "RelLab_PorMovimientoFechaHora");

    //        entity.HasIndex(e => e.TrabajadorCuil, "RelLab_PorTrabajadorCUIL");

    //        entity.Property(e => e.ActividadCodigo)
    //            .HasMaxLength(6)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AfiprelacionesLaboralesInterno).HasColumnName("AFIPRelacionesLaboralesInterno");
    //        entity.Property(e => e.AltaClaveFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.AltaClaveRegistro)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AportesRegimen)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.BajaClaveFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.BajaClaveRegistro)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CategoriaProfesionalCodigo)
    //            .HasMaxLength(6)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cct)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CCT");
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.FormularioAgropecuarioNumero)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ModalidadContratoCodigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.MovimientoCodigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.ObraSocialCodigo)
    //            .HasMaxLength(6)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PuestoDesempeniadoCodigo)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RectificacionMarca)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ServicioTipo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SituacionBajaCodigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabajadorApellidoNombre)
    //            .HasMaxLength(55)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TrabajadorCuil).HasColumnName("TrabajadorCUIL");
    //    });

    //    modelBuilder.Entity<RespuestaContratista>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.Property(e => e.Contratista)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EstadoAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoSituacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<RespuestaCuestionario>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RespuestasCuestionario");

    //        entity.Property(e => e.EstadoAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoSituacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Respuesta)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RespuestaFormulario>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RespuestasFormulario");

    //        entity.Property(e => e.CompletadoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.CreacionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.FechaSrt)
    //            .HasColumnType("datetime")
    //            .HasColumnName("FechaSRT");
    //        entity.Property(e => e.NotificacionFecha).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<RespuestasFormularioRel>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("ResForRel_PorInterno");

    //        entity.ToTable("RespuestasFormularioRel");
    //    });

    //    modelBuilder.Entity<RespuestaGremio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RespuestasGremio");

    //        entity.Property(e => e.EstadoAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoSituacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<RespuestaResponsable>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("RespuestasResponsable");

    //        entity.Property(e => e.Cargo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EntidadOtorganteTitulo)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstadoAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoSituacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Matricula)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Responsable)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TituloHabilitante)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Sistema>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Sis_PorInterno");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Srtaseguradora>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoAseguradoras");

    //        entity.ToTable("SRTAseguradoras");

    //        entity.Property(e => e.Cart).HasColumnName("CART");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtaseguradorasArea>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTAsegu__0A430DE8A7AF9E95");

    //        entity.ToTable("SRTAseguradorasAreas");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoAseguradorasAreas");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(38)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Srtcesione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCesio__0A430DE88A800972");

    //        entity.ToTable("SRTCesiones");

    //        entity.Property(e => e.Cartcesora).HasColumnName("CARTCESORA");
    //        entity.Property(e => e.Cartreceptora).HasColumnName("CARTRECEPTORA");
    //        entity.Property(e => e.Derogacion).HasColumnName("DEROGACION");
    //        entity.Property(e => e.Fcesion).HasColumnName("FCESION");
    //        entity.Property(e => e.Fcorterecaudacion).HasColumnName("FCORTERECAUDACION");
    //        entity.Property(e => e.Fpresentacion).HasColumnName("FPRESENTACION");
    //        entity.Property(e => e.Fresolucion).HasColumnName("FRESOLUCION");
    //        entity.Property(e => e.Nresolucion).HasColumnName("NRESOLUCION");
    //        entity.Property(e => e.Retroactiva).HasColumnName("RETROACTIVA");
    //        entity.Property(e => e.Tipooperacion)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .HasColumnName("TIPOOPERACION");
    //    });

    //    modelBuilder.Entity<SrtcnoEstado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCnoEs__0A430DE8E8087651");

    //        entity.ToTable("SRTCnoEstado");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoCnoEstado");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(26)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<Srtcomercializador>(entity =>
    //    {
    //        entity.HasKey(e => e.SrtcomercializadorInterno).HasName("SRTCom_PorSRTComercializadorInterno");

    //        entity.ToTable("SRTComercializador");

    //        entity.HasIndex(e => e.Cuil, "SRTCom_PorCUIL");

    //        entity.HasIndex(e => e.ReferenteDatosInterno, "SRTCom_PorReferenteDatosInterno");

    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.AplicaIva).HasColumnName("AplicaIVA");
    //        entity.Property(e => e.CanalInterviniente)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Matricula)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Movil)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtcomercializadorAdicionalPoliza>(entity =>
    //    {
    //        entity.HasKey(e => e.SrtcomercializadorAdicionalPolizaInterno).HasName("SRTComAdi_PorSRTComercializadorAdicionalPolizaInterno");

    //        entity.ToTable("SRTComercializadorAdicionalPoliza");

    //        entity.HasIndex(e => e.SrtcomercializadorInterno, "SRTComAdi_PorSRTComercializadorInterno");

    //        entity.HasIndex(e => e.SrtpolizaInterno, "SRTComAdi_PorSRTPolizaInterno");

    //        entity.Property(e => e.SrtcomercializadorAdicionalPolizaInterno).HasColumnName("SRTComercializadorAdicionalPolizaInterno");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.SrtpolizaInterno).HasColumnName("SRTPolizaInterno");
    //    });

    //    modelBuilder.Entity<SrtcomisionesMedica>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTComis__0A430DE8D0462CCA");

    //        entity.ToTable("SRTComisionesMedicas");

    //        entity.Property(e => e.Asdireccion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("ASDIRECCION");
    //        entity.Property(e => e.Asidlocalidad).HasColumnName("ASIDLOCALIDAD");
    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .HasColumnName("CODIGO");
    //        entity.Property(e => e.Homologa).HasColumnName("HOMOLOGA");
    //        entity.Property(e => e.Idprovincia).HasColumnName("IDPROVINCIA");
    //        entity.Property(e => e.Latitud).HasColumnName("LATITUD");
    //        entity.Property(e => e.Longitud).HasColumnName("LONGITUD");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //        entity.Property(e => e.Tramitemedico).HasColumnName("TRAMITEMEDICO");
    //    });

    //    modelBuilder.Entity<SrtcronicosEstado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCroni__0A430DE86C3E5DBF");

    //        entity.ToTable("SRTCronicosEstados");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtcronicosIncapacidade>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCroni__0A430DE84425DE5E");

    //        entity.ToTable("SRTCronicosIncapacidades");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoCronicosIncapacidades");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtcronicosRecalificacione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCroni__0A430DE874C9074C");

    //        entity.ToTable("SRTCronicosRecalificaciones");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoCronicosRecalificaciones");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(16)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtcronicosTiposPeriodicidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCroni__0A430DE81AB4DD7B");

    //        entity.ToTable("SRTCronicosTiposPeriodicidad");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoCronicosTiposPeriodicidad");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtcronicosTraslado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCroni__0A430DE8225FB863");

    //        entity.ToTable("SRTCronicosTraslados");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoCronicosTraslados");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(18)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtcuitesAsociado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTCuite__0A430DE8B81E7D79");

    //        entity.ToTable("SRTCuitesAsociados");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.CuitAnterior).HasColumnName("CUIT_ANTERIOR");
    //        entity.Property(e => e.FechaNovedad)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("FECHA_NOVEDAD");
    //    });

    //    modelBuilder.Entity<SrtentidadProperty>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTEntid__0A430DE859C5816F");

    //        entity.ToTable("SRTEntidadProperties");

    //        entity.Property(e => e.Tepnombre)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("TEPNOMBRE");
    //    });

    //    modelBuilder.Entity<Srtenvio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTE_x_Interno");

    //        entity.ToTable("SRTEnvios");

    //        entity.HasIndex(e => e.FechaHora, "SRTE_x_FechaHora");

    //        entity.HasIndex(e => e.NombreArchivo, "SRTE_x_NombreArchivo");

    //        entity.Property(e => e.FechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.NombreArchivo)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoArchivo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<SrtenviosProgramacionAnualPrevencion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTEPAP_PorInterno");

    //        entity.ToTable("SRTEnviosProgramacionAnualPrevencion");

    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ArchivoTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<SrtenviosProgramacionAnualPrevencionDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTEPAPD_PorInterno");

    //        entity.ToTable("SRTEnviosProgramacionAnualPrevencionDetalle");

    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(4000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtenviosRgrl>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTERGRL_x_Interno");

    //        entity.ToTable("SRTEnviosRGRL");

    //        entity.HasIndex(e => e.ArchivoNombre, "SRTERGRL_x_ArchivoNombre");

    //        entity.HasIndex(e => e.ArchivoTipo, "SRTERGRL_x_ArchivoTipo");

    //        entity.HasIndex(e => e.EnvioFechaHora, "SRTERGRL_x_EnvioFechaHora");

    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ArchivoTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<SrtenviosRgrlrespuesta>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTERGRLR_x_Interno");

    //        entity.ToTable("SRTEnviosRGRLRespuestas");

    //        entity.HasIndex(e => e.RespuestasFormularioInterno, "SRTERGRLR_x_RespuestasFormular");

    //        entity.HasIndex(e => e.SrtenviosRgrlinterno, "SRTERGRLR_x_SRTEnviosRGRLInter");

    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(4000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtenviosRgrlinterno).HasColumnName("SRTEnviosRGRLInterno");
    //    });

    //    modelBuilder.Entity<SrtenviosSiniestro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTES_x_Interno");

    //        entity.ToTable("SRTEnviosSiniestros");

    //        entity.HasIndex(e => e.EnviosInterno, "SRTES_x_EnviosInterno");

    //        entity.HasIndex(e => e.SiniestroInterno, "SRTES_x_SiniestroInterno");

    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtenviosVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTEV_PorInterno");

    //        entity.ToTable("SRTEnviosVisitas");

    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(260)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ArchivoTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<SrtenviosVisitasDetalle>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTEVD_PorInterno");

    //        entity.ToTable("SRTEnviosVisitasDetalle");

    //        entity.Property(e => e.Registro).HasColumnType("text");
    //        entity.Property(e => e.SrtenviosVisitasInterno).HasColumnName("SRTEnviosVisitasInterno");
    //    });

    //    modelBuilder.Entity<SrtenviosVisitasDetalleFix030302>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTEnvVisDet_FixRelFec");

    //        entity.ToTable("SRTEnviosVisitasDetalle_Fix_03_03_02");

    //        entity.Property(e => e.Nuevo)
    //            .HasMaxLength(40)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SrtenviosVisitasDetalleInterno).HasColumnName("SRTEnviosVisitasDetalleInterno");
    //        entity.Property(e => e.Viejo).HasColumnType("text");
    //    });

    //    modelBuilder.Entity<SrteserviciosSector>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTEServ__0A430DE8C6C95050");

    //        entity.ToTable("SRTEServiciosSector");

    //        entity.Property(e => e.Catdescripcion)
    //            .HasMaxLength(99)
    //            .IsUnicode(false)
    //            .HasColumnName("CATDESCRIPCION");
    //        entity.Property(e => e.Catnombre)
    //            .HasMaxLength(24)
    //            .IsUnicode(false)
    //            .HasColumnName("CATNOMBRE");
    //    });

    //    modelBuilder.Entity<SrteserviciosTipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTEServ__0A430DE8BF986CD5");

    //        entity.ToTable("SRTEServiciosTipo");

    //        entity.Property(e => e.Ttradescripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("TTRADESCRIPCION");
    //        entity.Property(e => e.Ttraid).HasColumnName("TTRAID");
    //        entity.Property(e => e.Ttraidcategoria).HasColumnName("TTRAIDCATEGORIA");
    //        entity.Property(e => e.Ttraidtipoactor).HasColumnName("TTRAIDTIPOACTOR");
    //        entity.Property(e => e.Ttranombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("TTRANOMBRE");
    //    });

    //    modelBuilder.Entity<SrtestablecimientoTiposEstablecimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTEstab__0A430DE8A0D1E547");

    //        entity.ToTable("SRTEstablecimientoTiposEstablecimientos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoEstablecimientoTiposEstablecimientos");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtexpDiagnostico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTExpDi__0A430DE8A6718DEA");

    //        entity.ToTable("SRTExpDiagnosticos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoExpDiagnosticos");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(81)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtexpedientesMotivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTExped__0A430DE878669861");

    //        entity.ToTable("SRTExpedientesMotivo");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoExpedientesMotivo");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(51)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtfirmantePoliza>(entity =>
    //    {
    //        entity.HasKey(e => e.SrtfirmantePolizaInterno).HasName("SRTFirPol_PorSRTFirmantePolizaInterno");

    //        entity.ToTable("SRTFirmantePoliza");

    //        entity.HasIndex(e => e.Cuil, "SRTFirPol_PorCUIL");

    //        entity.HasIndex(e => e.ReferenteDatosInterno, "SRTFirPol_PorReferenteDatosInterno");

    //        entity.Property(e => e.SrtfirmantePolizaInterno).HasColumnName("SRTFirmantePolizaInterno");
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Denominacion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrthospitalesPublico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTHospi__0A430DE8138B4440");

    //        entity.ToTable("SRTHospitalesPublicos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoHospitalesPublicos");

    //        entity.Property(e => e.Altura)
    //            .HasColumnType("numeric(6, 1)")
    //            .HasColumnName("ALTURA");
    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Codigopostal).HasColumnName("CODIGOPOSTAL");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Domicilio)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("DOMICILIO");
    //        entity.Property(e => e.Localidadesid).HasColumnName("LOCALIDADESID");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(79)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtindicesRipte>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTIndic__0A430DE889BEEAA4");

    //        entity.ToTable("SRTIndicesRIPTE");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoIndicesRIPTE");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.FechaCarga)
    //            .HasColumnType("datetime")
    //            .HasColumnName("FECHA_CARGA");
    //        entity.Property(e => e.InicioVigencia).HasColumnName("INICIO_VIGENCIA");
    //        entity.Property(e => e.Valor)
    //            .HasColumnType("numeric(7, 2)")
    //            .HasColumnName("VALOR");
    //    });

    //    modelBuilder.Entity<Srtlocalidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("SRTLocalidad");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(47)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NombreCompleto)
    //            .HasMaxLength(59)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NombreProvincia)
    //            .HasMaxLength(9)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProvinciaDgi).HasColumnName("ProvinciaDGI");
    //    });

    //    modelBuilder.Entity<SrtlocalidadCodPostal>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("SRTLocalidadCodPostal");

    //        entity.Property(e => e.CodigoSrt)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("CodigoSRT");
    //    });

    //    modelBuilder.Entity<Srtlocalidade>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoLocalidades");

    //        entity.ToTable("SRTLocalidades");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoLocalidades");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .HasColumnName("CODIGO");
    //        entity.Property(e => e.Fechabaja).HasColumnName("FECHABAJA");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(47)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //        entity.Property(e => e.Provinciadgi).HasColumnName("PROVINCIADGI");
    //        entity.Property(e => e.Provinciaid).HasColumnName("PROVINCIAID");
    //    });

    //    modelBuilder.Entity<SrtloteAvisoObra>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLotAviObr_PorInterno");

    //        entity.ToTable("SRTLoteAvisoObra");

    //        entity.HasIndex(e => e.AvisoObraInterno, "SRTLotAviObr_PorAvisoObraInterno");

    //        entity.HasIndex(e => new { e.EnvioFecha, e.EnvioSecuencia }, "SRTLotAviObr_PorEnvioFecha");

    //        entity.HasIndex(e => e.ModificacionFecha, "SRTLotAviObr_PorModificacionFecha");

    //        entity.HasIndex(e => e.ObraNumero, "SRTLotAviObr_PorObraNumero");

    //        entity.HasIndex(e => e.RegistroTipo, "SRTLotAviObr_PorRegistroTipo");

    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Registro).IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtloteDemandasJudiciale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLotDemJud_PorInterno");

    //        entity.ToTable("SRTLoteDemandasJudiciales");

    //        entity.HasIndex(e => e.DemandasJudicialesInterno, "SRTLotDemJud_PorDemandasJudicialesInterno");

    //        entity.HasIndex(e => e.EnvioFechaHora, "SRTLotDemJud_PorEnvioFecha");

    //        entity.HasIndex(e => e.InternoReferencia, "SRTLotDemJud_PorInternoReferencia");

    //        entity.HasIndex(e => e.ModificacionFechaHora, "SRTLotDemJud_PorModificacionFechaHora");

    //        entity.HasIndex(e => e.RegistroTipo, "SRTLotDemJud_PorRegistroTipo");

    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ModificacionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Registro).IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtloteInvestigacionAt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLotInvAT_PorInterno");

    //        entity.ToTable("SRTLoteInvestigacionAT");

    //        entity.HasIndex(e => e.EnvioFecha, "SRTLotInvAT_PorEnvioFecha");

    //        entity.HasIndex(e => e.InternoReferencia, "SRTLotInvAT_PorInternoReferencia");

    //        entity.HasIndex(e => e.InvestigacionAtinterno, "SRTLotInvAT_PorInvestigacionATInterno");

    //        entity.HasIndex(e => e.ModificacionFecha, "SRTLotInvAT_PorModificacionFecha");

    //        entity.HasIndex(e => e.RegistroTipo, "SRTLotInvAT_PorRegistroTipo");

    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //        entity.Property(e => e.Registro).IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtlotePese>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLotPESE_PorInterno");

    //        entity.ToTable("SRTLotePESE");

    //        entity.HasIndex(e => e.RegistroTipo, "SRTLotPESEPorRegistroTipo");

    //        entity.HasIndex(e => e.EnvioFechaHora, "SRTLotPESE_PorEnvioFechaHora");

    //        entity.HasIndex(e => e.InternoReferencia, "SRTLotPESE_PorInternoReferencia");

    //        entity.HasIndex(e => e.ModificacionFechaHora, "SRTLotPESE_PorModificacionFechaHora");

    //        entity.HasIndex(e => e.PesecaratulaInterno, "SRTLotPESE_PorPESECaratulaInternoInterno");

    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ModificacionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //        entity.Property(e => e.Registro).IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtloteVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLotVis_PorInterno");

    //        entity.ToTable("SRTLoteVisitas");

    //        entity.HasIndex(e => e.EnvioFecha, "SRTLotVis_PorEnvioFecha");

    //        entity.HasIndex(e => e.InternoReferencia, "SRTLotVis_PorInternoReferencia");

    //        entity.HasIndex(e => e.ModificacionFecha, "SRTLotVis_PorModificacionFecha");

    //        entity.HasIndex(e => e.RegistroTipo, "SRTLotVis_PorRegistroTipo");

    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Registro).IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtloteVisitasFix030302>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLotVis_FixRelFec");

    //        entity.ToTable("SRTLoteVisitas_Fix_03_03_02");

    //        entity.Property(e => e.Nuevo)
    //            .HasMaxLength(40)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SrtloteVisitasInterno).HasColumnName("SRTLoteVisitasInterno");
    //        entity.Property(e => e.Viejo).IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtlotesSiniestro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTLS_PorInterno");

    //        entity.ToTable("SRTLotesSiniestros");

    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<SrtmotivosBaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTMotiv__0A430DE864A423BD");

    //        entity.ToTable("SRTMotivosBaja");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(45)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtmudenunciasTiposCodigosMotivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTMUDTCM_PorInterno");

    //        entity.ToTable("SRTMUDenunciasTiposCodigosMotivos");

    //        entity.HasIndex(e => e.Codigo, "SRTMUDTCM_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Normativa)
    //            .HasMaxLength(21)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtmudenunciasTmotivosBaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUDenunciasTMotivosBaja");

    //        entity.ToTable("SRTMUDenunciasTMotivosBaja");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(34)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtmuprogramasMuestra>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTMUPro__0A430DE89B4035A2");

    //        entity.ToTable("SRTMUProgramasMuestras");

    //        entity.HasIndex(e => e.Codigoprograma, "PorCodigoMUProgramasMuestras");

    //        entity.Property(e => e.Codigomuestra).HasColumnName("CODIGOMUESTRA");
    //        entity.Property(e => e.Codigoprograma).HasColumnName("CODIGOPROGRAMA");
    //        entity.Property(e => e.Nromuestra).HasColumnName("NROMUESTRA");
    //    });

    //    modelBuilder.Entity<SrtmuresultadoVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUResultadoVisitas");

    //        entity.ToTable("SRTMUResultadoVisitas");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(54)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtmutipoPrograma>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUTipoProgramas");

    //        entity.ToTable("SRTMUTipoProgramas");

    //        entity.Property(e => e.Tpdescripcion)
    //            .HasMaxLength(65)
    //            .IsUnicode(false)
    //            .HasColumnName("TPDESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtmutiposEstado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUTiposEstados");

    //        entity.ToTable("SRTMUTiposEstados");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtmutiposObra>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTMUTip__0A430DE84A4681F1");

    //        entity.ToTable("SRTMUTiposObras");

    //        entity.Property(e => e.Interno).ValueGeneratedNever();
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(84)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtmutiposResultado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUTiposResultados");

    //        entity.ToTable("SRTMUTiposResultados");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(49)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtmutiposVisita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUTiposVisitas");

    //        entity.ToTable("SRTMUTiposVisitas");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(27)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtmuvisitasTmotivosBaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoMUVisitasTMotivosBaja");

    //        entity.ToTable("SRTMUVisitasTMotivosBaja");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(57)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtoperacionesContrato>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTOpera__0A430DE84862D173");

    //        entity.ToTable("SRTOperacionesContratos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoOperacionesContratos");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcionbreve)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCIONBREVE");
    //        entity.Property(e => e.Tipooperacion)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .HasColumnName("TIPOOPERACION");
    //    });

    //    modelBuilder.Entity<Srtpdestado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPDEst__0A430DE86733A989");

    //        entity.ToTable("SRTPDEstado");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtpdmotivoSorteo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPDMot__0A430DE8B978AF25");

    //        entity.ToTable("SRTPDMotivoSorteo");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(97)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Descripcionbreve)
    //            .HasMaxLength(23)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCIONBREVE");
    //    });

    //    modelBuilder.Entity<Srtpdmovimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPDMov__0A430DE8F1F87904");

    //        entity.ToTable("SRTPDMovimiento");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoPDMovimiento");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcionbreve)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCIONBREVE");
    //        entity.Property(e => e.Tipooperacion)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .HasColumnName("TIPOOPERACION");
    //    });

    //    modelBuilder.Entity<Srtpdoperacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPDOpe__0A430DE8C5C082C1");

    //        entity.ToTable("SRTPDOperacion");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoPDOperacion");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcionbreve)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCIONBREVE");
    //        entity.Property(e => e.Tipooperacion)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .HasColumnName("TIPOOPERACION");
    //    });

    //    modelBuilder.Entity<Srtpoliza>(entity =>
    //    {
    //        entity.HasKey(e => e.SrtpolizaInterno).HasName("SRTPol_PorSRTPolizaInterno");

    //        entity.ToTable("SRTPoliza");

    //        entity.HasIndex(e => e.Cuit, "SRTPol_PorCUIT");

    //        entity.HasIndex(e => e.FirmanteArtinterno, "SRTPol_PorFirmanteARTInterno");

    //        entity.HasIndex(e => e.FirmanteEmpleadorInterno, "SRTPol_PorFirmanteEmpleadorInterno");

    //        entity.HasIndex(e => e.Numero, "SRTPol_PorNumero");

    //        entity.HasIndex(e => e.RefEmpleadorInterno, "SRTPol_PorRefEmpleadorInterno");

    //        entity.HasIndex(e => e.SrtcomercializadorInterno, "SRTPol_PorSRTComercializadorInterno");

    //        entity.Property(e => e.SrtpolizaInterno).HasColumnName("SRTPolizaInterno");
    //        entity.Property(e => e.AlicuotaCuotaVariable).HasColumnName("Alicuota_CuotaVariable");
    //        entity.Property(e => e.AlicuotaFfe).HasColumnName("Alicuota_FFE");
    //        entity.Property(e => e.AlicuotaNivel).HasColumnName("Alicuota_Nivel");
    //        entity.Property(e => e.AlicuotaPagoIlt).HasColumnName("Alicuota_PagoILT");
    //        entity.Property(e => e.AlicuotaSumaFija).HasColumnName("Alicuota_SumaFija");
    //        entity.Property(e => e.Bonificacion)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.ClausulaPenal)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EmpleadorDenominacion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Denominacion");
    //        entity.Property(e => e.EmpleadorDomicilioAltura)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Altura");
    //        entity.Property(e => e.EmpleadorDomicilioCalle)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Calle");
    //        entity.Property(e => e.EmpleadorDomicilioCp).HasColumnName("Empleador_Domicilio_CP");
    //        entity.Property(e => e.EmpleadorDomicilioDepto)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Depto");
    //        entity.Property(e => e.EmpleadorDomicilioLocalidadCodigo).HasColumnName("Empleador_Domicilio_Localidad_Codigo");
    //        entity.Property(e => e.EmpleadorDomicilioLocalidadDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Localidad_Descripcion");
    //        entity.Property(e => e.EmpleadorDomicilioPiso)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Piso");
    //        entity.Property(e => e.EmpleadorDomicilioProvinciaCodigo).HasColumnName("Empleador_Domicilio_Provincia_Codigo");
    //        entity.Property(e => e.EmpleadorDomicilioProvinciaDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Provincia_Descripcion");
    //        entity.Property(e => e.EmpleadorEmail)
    //            .HasMaxLength(63)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Email");
    //        entity.Property(e => e.EmpleadorMovil)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Movil");
    //        entity.Property(e => e.EmpleadorTelefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Telefono");
    //        entity.Property(e => e.EstadoCodigo).HasColumnName("Estado_Codigo");
    //        entity.Property(e => e.EstadoFecha)
    //            .HasColumnType("datetime")
    //            .HasColumnName("Estado_Fecha");
    //        entity.Property(e => e.FirmanteArtinterno).HasColumnName("FirmanteARTInterno");
    //        entity.Property(e => e.MovimientoCodigoOperacion).HasColumnName("Movimiento_CodigoOperacion");
    //        entity.Property(e => e.MovimientoFecha)
    //            .HasColumnType("datetime")
    //            .HasColumnName("Movimiento_Fecha");
    //        entity.Property(e => e.MovimientoPdmId).HasColumnName("Movimiento_PdmId");
    //        entity.Property(e => e.ReferenciaArt)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("ReferenciaART");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
    //        entity.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");
    //    });

    //    modelBuilder.Entity<SrtpolizaMovimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTPolMov_PorInterno");

    //        entity.ToTable("SRTPolizaMovimientos");

    //        entity.HasIndex(e => e.OperacionCodigo, "SRTPolMov_PorOperacionCodigo");

    //        entity.HasIndex(e => e.OperacionFecha, "SRTPolMov_PorOperacionFecha");

    //        entity.HasIndex(e => e.PdmId, "SRTPolMov_PorPdmId");

    //        entity.HasIndex(e => e.SrtpolizaInterno, "SRTPolMov_PorSRTPolizaInterno");

    //        entity.Property(e => e.OperacionFecha).HasColumnType("datetime");
    //        entity.Property(e => e.SrtpolizaInterno).HasColumnName("SRTPolizaInterno");
    //    });

    //    modelBuilder.Entity<SrtprestacionesDinerariasEstado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPrest__0A430DE8B164FB30");

    //        entity.ToTable("SRTPrestacionesDinerariasEstados");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtprestacionesDinerariasMotivosBaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPrest__0A430DE81701A515");

    //        entity.ToTable("SRTPrestacionesDinerariasMotivosBajas");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(65)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtprestacionesDinerariasOrgInterviniente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPrest__0A430DE849DC8552");

    //        entity.ToTable("SRTPrestacionesDinerariasOrgIntervinientes");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(29)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Fechabaja).HasColumnName("FECHABAJA");
    //    });

    //    modelBuilder.Entity<SrtprestacionesDinerariasSisResponsabilidade>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPrest__0A430DE82C3DBA1F");

    //        entity.ToTable("SRTPrestacionesDinerariasSisResponsabilidades");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(30)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtprestacionesDinerariasTiposPrestacione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPrest__0A430DE8ED7A3B4F");

    //        entity.ToTable("SRTPrestacionesDinerariasTiposPrestaciones");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(14)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Srtprovincia>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTProvi__0A430DE8B22B81B4");

    //        entity.ToTable("SRTProvincias");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //        entity.Property(e => e.Provinciadgi).HasColumnName("PROVINCIADGI");
    //    });

    //    modelBuilder.Entity<SrtpublicacionesCiiu>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTPubli__0A430DE8DE63BF5B");

    //        entity.ToTable("SRTPublicacionesCIIU");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(128)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Formulario)
    //            .HasMaxLength(18)
    //            .IsUnicode(false)
    //            .HasColumnName("FORMULARIO");
    //    });

    //    modelBuilder.Entity<SrtpublicacionesCiiuconversion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoPublicacionesCIIUConversion");

    //        entity.ToTable("SRTPublicacionesCIIUConversion");

    //        entity.Property(e => e.Rev2Ciiu1d).HasColumnName("REV2_CIIU_1D");
    //        entity.Property(e => e.Rev2Ciiu6d).HasColumnName("REV2_CIIU_6D");
    //        entity.Property(e => e.Rev2Descripcion)
    //            .HasMaxLength(128)
    //            .IsUnicode(false)
    //            .HasColumnName("REV2_DESCRIPCION");
    //        entity.Property(e => e.Rev3Ciiu1d).HasColumnName("REV3_CIIU_1D");
    //        entity.Property(e => e.Rev3Ciiu6d).HasColumnName("REV3_CIIU_6D");
    //        entity.Property(e => e.Rev3Descripcion)
    //            .HasMaxLength(128)
    //            .IsUnicode(false)
    //            .HasColumnName("REV3_DESCRIPCION");
    //        entity.Property(e => e.Rev4Ciiu1d).HasColumnName("REV4_CIIU_1D");
    //        entity.Property(e => e.Rev4Ciiu6d).HasColumnName("REV4_CIIU_6D");
    //        entity.Property(e => e.Rev4Descripcion)
    //            .HasMaxLength(128)
    //            .IsUnicode(false)
    //            .HasColumnName("REV4_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtrecReferencia>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTRecRe__0A430DE8BE31B4A5");

    //        entity.ToTable("SRTRecReferencias");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtregistroPrestadorTmotivosBaja>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTRegis__0A430DE87E871530");

    //        entity.ToTable("SRTRegistroPrestadorTMotivosBaja");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(52)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtregistroPrestadorTprestadore>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTRegis__0A430DE8C6453BC1");

    //        entity.ToTable("SRTRegistroPrestadorTPrestadores");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(16)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtregistroPrestadorTservicio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTRPTS_x_PorInterno");

    //        entity.ToTable("SRTRegistroPrestadorTServicios");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(64)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtregistroPrestadorTservicios202411191554>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTRegis__0A430DE8B093732A");

    //        entity.ToTable("SRTRegistroPrestadorTServicios_202411191554");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(28)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadAgenteCausante>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE84B519FD4");

    //        entity.ToTable("SRTSiniestralidadAgenteCausante");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSiniestralidadAgenteCausante");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadAgenteMaterialAsociado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE82DF78D63");

    //        entity.ToTable("SRTSiniestralidadAgenteMaterialAsociado");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSiniestralidadAgenteMaterialAsociado");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadCiuo88>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8D7E7115E");

    //        entity.ToTable("SRTSiniestralidadCIUO88");

    //        entity.Property(e => e.Ciuo88).HasColumnName("CIUO88");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadCodigoSiniestro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE89ADC6E0D");

    //        entity.ToTable("SRTSiniestralidadCodigoSiniestro");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(18)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .HasColumnName("TIPO");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadDiagnostico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8D5FEE13A");

    //        entity.ToTable("SRTSiniestralidadDiagnostico");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(129)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Diagnostico)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .HasColumnName("DIAGNOSTICO");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadEgreso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8B471D514");

    //        entity.ToTable("SRTSiniestralidadEgreso");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(48)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Egreso)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .HasColumnName("EGRESO");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadFormaAccidente>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE85E431B93");

    //        entity.ToTable("SRTSiniestralidadFormaAccidente");

    //        entity.Property(e => e.DescripcionFormaAccidente)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadGradoIncapacidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8BDCD9647");

    //        entity.ToTable("SRTSiniestralidadGradoIncapacidad");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSiniestralidadGradoIncapacidad");

    //        entity.Property(e => e.Brevedescrip)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("BREVEDESCRIP");
    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Gradoincapacidad)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .HasColumnName("GRADOINCAPACIDAD");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadLesion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8D32998AF");

    //        entity.ToTable("SRTSiniestralidadLesion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(37)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Lesion).HasColumnName("LESION");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadMotivoCeseipp>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8217E7F9A");

    //        entity.ToTable("SRTSiniestralidadMotivoCESEIPP");

    //        entity.HasIndex(e => e.Codigocese, "PorCodigoSiniestralidadMotivoCESEIPP");

    //        entity.Property(e => e.Codigocese)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CODIGOCESE");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(49)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadTipoContingencium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE849EB7DC4");

    //        entity.ToTable("SRTSiniestralidadTipoContingencia");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSiniestralidadTipoContingencia");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false)
    //            .HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(38)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadTipoSiniestro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8E6DD664D");

    //        entity.ToTable("SRTSiniestralidadTipoSiniestros");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .HasColumnName("TIPO");
    //    });

    //    modelBuilder.Entity<SrtsiniestralidadZonaCuerpo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSinie__0A430DE8F48E00ED");

    //        entity.ToTable("SRTSiniestralidadZonaCuerpo");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(67)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //        entity.Property(e => e.Zonacuerpo).HasColumnName("ZONACUERPO");
    //    });

    //    modelBuilder.Entity<Srtspdestado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSPDEs__0A430DE8C8450D3D");

    //        entity.ToTable("SRTSPDEstado");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtsvccexamenMedico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCE__0A430DE8B6F97919");

    //        entity.ToTable("SRTSVCCExamenMedico");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCExamenMedico");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctcaracteristicasEquipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE8F97B59ED");

    //        entity.ToTable("SRTSVCCTCaracteristicasEquipos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCTCaracteristicasEquipos");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Srtsvcctcontratacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE849F39F51");

    //        entity.ToTable("SRTSVCCTContratacion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctelementosProteccionPersonal>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE8FED5ACC3");

    //        entity.ToTable("SRTSVCCTElementosProteccionPersonal");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(35)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Srtsvcctfrecuencium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE89EA44864");

    //        entity.ToTable("SRTSVCCTFrecuencia");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCTFrecuencia");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctmedidasPreventiva>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE821C143BF");

    //        entity.ToTable("SRTSVCCTMedidasPreventivas");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCTMedidasPreventivas");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctmetodosProcesadosImagene>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE8A2782693");

    //        entity.ToTable("SRTSVCCTMetodosProcesadosImagenes");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctmodoEmpleo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE87D14A3A2");

    //        entity.ToTable("SRTSVCCTModoEmpleo");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCTModoEmpleo");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(25)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctmotivosPresentacione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE870303EDB");

    //        entity.ToTable("SRTSVCCTMotivosPresentaciones");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(24)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Srtsvcctrepresentacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE8490F6405");

    //        entity.ToTable("SRTSVCCTRepresentacion");

    //        entity.HasIndex(e => e.Codigo, "PorCodigo");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(21)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Srtsvcctsustancia>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE849869BC5");

    //        entity.ToTable("SRTSVCCTSustancias");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCTSustancias");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Codigoesop).HasColumnName("CODIGOESOP");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(249)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvccttipoProfesionalResponsable>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE84405B73E");

    //        entity.ToTable("SRTSVCCTTipoProfesionalResponsable");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(39)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvccttiposEquipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE8A8008C44");

    //        entity.ToTable("SRTSVCCTTiposEquipos");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvccttiposFuentesEquipo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SRTSVCCTTFE_PorInterno");

    //        entity.ToTable("SRTSVCCTTiposFuentesEquipos");

    //        entity.HasIndex(e => e.Codigo, "SRTSVCCTTFE_PorCodigo");

    //        entity.HasIndex(e => e.Descripcion, "SRTSVCCTTFE_PorDescripcion");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(15)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SrtsvccttiposRadiacione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE8D2F084C0");

    //        entity.ToTable("SRTSVCCTTiposRadiaciones");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(29)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctunidadesMedida>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE88491C913");

    //        entity.ToTable("SRTSVCCTUnidadesMedidas");

    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtsvcctusoOrigen>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTSVCCT__0A430DE86CB597C6");

    //        entity.ToTable("SRTSVCCTUsoOrigen");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoSVCCTUsoOrigen");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(34)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrttasasBna>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PorInternoTasasBNA");

    //        entity.ToTable("SRTTasasBNA");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoTasasBNA");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.FechaCarga)
    //            .HasColumnType("datetime")
    //            .HasColumnName("FECHA_CARGA");
    //        entity.Property(e => e.InicioVigencia).HasColumnName("INICIO_VIGENCIA");
    //        entity.Property(e => e.Valor)
    //            .HasColumnType("numeric(5, 3)")
    //            .HasColumnName("VALOR");
    //    });

    //    modelBuilder.Entity<SrttiposDocumento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTTipos__0A430DE874E1414D");

    //        entity.ToTable("SRTTiposDocumentos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoTiposDocumentos");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(24)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrttiposOrganismo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTTipos__0A430DE80A9A3053");

    //        entity.ToTable("SRTTiposOrganismo");

    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //    });

    //    modelBuilder.Entity<SrtventanillaArtestado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTVenta__0A430DE8C482E547");

    //        entity.ToTable("SRTVentanillaARTEstados");

    //        entity.HasIndex(e => e.Codigo, "PorCodigo");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<SrtventanillaArttipoRequerimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK__SRTVenta__0A430DE8F14F84F0");

    //        entity.ToTable("SRTVentanillaARTTipoRequerimientos");

    //        entity.HasIndex(e => e.Codigo, "PorCodigoVentanillaARTTipoRequerimientos");

    //        entity.Property(e => e.Codigo).HasColumnName("CODIGO");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("DESCRIPCION");
    //    });

    //    modelBuilder.Entity<Ssnafectacione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNAfe_PorInterno");

    //        entity.ToTable("SSNAfectaciones");

    //        entity.HasIndex(e => e.Codigo, "SSNAfe_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Ssnaseguradora>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNAse_PorInterno");

    //        entity.ToTable("SSNAseguradoras");

    //        entity.HasIndex(e => e.Codigo, "SSNAse_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnbalanceCuenta>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNBalCue_PorInterno");

    //        entity.ToTable("SSNBalanceCuentas");

    //        entity.HasIndex(e => e.SsnplaCueInterno, "SSNBalCue_PorSSNPlaCue_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNBalCue_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnsubRamInterno, "SSNBalCue_PorSSNSubRam_Interno");

    //        entity.Property(e => e.SsnplaCueInterno).HasColumnName("SSNPlaCue_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnsubRamInterno).HasColumnName("SSNSubRam_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<Ssnbanco>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNBan_PorInterno");

    //        entity.ToTable("SSNBancos");

    //        entity.HasIndex(e => e.CodigoBic, "SSNBan_PorCodigoBIC");

    //        entity.Property(e => e.CodigoBic)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoBIC");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Pais)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnbienesDeUsoDef>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNBiUsDe_PorInterno");

    //        entity.ToTable("SSNBienesDeUsoDef");

    //        entity.HasIndex(e => e.Codigo, "SSNBiUsDe_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnbienesUso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNBieUso_PorInterno");

    //        entity.ToTable("SSNBienesUso");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNBieUso_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnbiUsDeInterno, "SSNBieUso_PorSSNBiUsDe_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNBieUso_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AaantReexpresadas)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("AAAntReexpresadas");
    //        entity.Property(e => e.Altas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Bajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepsBajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepsPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DominioRodado)
    //            .HasMaxLength(16)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnbiUsDeInterno).HasColumnName("SSNBiUsDe_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.VoantReexpresado)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("VOAntReexpresado");
    //    });

    //    modelBuilder.Entity<SsncapitalesMinimo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNCM_PorInterno");

    //        entity.ToTable("SSNCapitalesMinimos");

    //        entity.HasIndex(e => e.Codigo, "SSNCM_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnconceptosEepn>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNCoEEPN_PorInterno");

    //        entity.ToTable("SSNConceptosEEPN");

    //        entity.HasIndex(e => e.Codigo, "SSNCoEEPN_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnconceptosFfep>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNCoFFEP_PorInterno");

    //        entity.ToTable("SSNConceptosFFEP");

    //        entity.HasIndex(e => e.Codigo, "SSNCoFFEP_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsncuentasPasivosMonExt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNCPME_PorInterno");

    //        entity.ToTable("SSNCuentasPasivosMonExt");

    //        entity.HasIndex(e => e.Codigo, "SSNCPME_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(22)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Ssndisponibilidade>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNDis_PorInterno");

    //        entity.ToTable("SSNDisponibilidades");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNDis_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnbanInterno, "SSNDis_PorSSNBan_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNDis_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNDis_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsntipCueInterno, "SSNDis_PorSSNTipCue_Interno");

    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NumeroDeCuenta)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SaldoEnPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoExtracto).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoMonedaOrig).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnbanInterno).HasColumnName("SSNBan_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsntipCueInterno).HasColumnName("SSNTipCue_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioBalanceCuenta>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvBalCue_PorInterno");

    //        entity.ToTable("SSNEnvioBalanceCuentas");

    //        entity.HasIndex(e => e.SsnbalCueInterno, "SSNEnvBalCue_PorSSNBalCue_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvBalCue_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnplaCueInterno, "SSNEnvBalCue_PorSSNPlaCue_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvBalCue_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnsubRamInterno, "SSNEnvBalCue_PorSSNSubRam_Interno");

    //        entity.Property(e => e.Cuenta)
    //            .HasMaxLength(22)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnbalCueInterno).HasColumnName("SSNBalCue_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnplaCueInterno).HasColumnName("SSNPlaCue_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnsubRamInterno).HasColumnName("SSNSubRam_Interno");
    //        entity.Property(e => e.SubRamo)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioBienesUso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvBieUso_PorInterno");

    //        entity.ToTable("SSNEnvioBienesUso");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNEnvBieUso_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnbiUsDeInterno, "SSNEnvBieUso_PorSSNBiUsDe_Interno");

    //        entity.HasIndex(e => e.SsnbieUsoInterno, "SSNEnvBieUso_PorSSNBieUso_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvBieUso_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvBieUso_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AaantReexpresadas)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("AAAntReexpresadas");
    //        entity.Property(e => e.Altas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Bajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DepsBajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepsPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DominioRodado)
    //            .HasMaxLength(16)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnbiUsDeInterno).HasColumnName("SSNBiUsDe_Interno");
    //        entity.Property(e => e.SsnbieUsoInterno).HasColumnName("SSNBieUso_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.VoantReexpresado)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("VOAntReexpresado");
    //    });

    //    modelBuilder.Entity<SsnenvioDisponibilidade>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvDis_PorInterno");

    //        entity.ToTable("SSNEnvioDisponibilidades");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNEnvDis_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnbanInterno, "SSNEnvDis_PorSSNBan_Interno");

    //        entity.HasIndex(e => e.SsndisInterno, "SSNEnvDis_PorSSNDis_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvDis_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNEnvDis_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvDis_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsntipCueInterno, "SSNEnvDis_PorSSNTipCue_Interno");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoBanco)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NumeroDeCuenta)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SaldoEnPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoExtracto).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoMonedaOrig).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnbanInterno).HasColumnName("SSNBan_Interno");
    //        entity.Property(e => e.SsndisInterno).HasColumnName("SSNDis_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsntipCueInterno).HasColumnName("SSNTipCue_Interno");
    //        entity.Property(e => e.TipoDeCuenta)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCapitalesMinimo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvEsCaMi_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCapitalesMinimos");

    //        entity.HasIndex(e => e.SsncmInterno, "SSNEnvEsCaMi_PorSSNCM_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvEsCaMi_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnesCaMiInterno, "SSNEnvEsCaMi_PorSSNEsCaMi_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvEsCaMi_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsncmInterno).HasColumnName("SSNCM_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnesCaMiInterno).HasColumnName("SSNEsCaMi_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCober>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvEstCob_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCober");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvEstCob_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNEnvEstCob_PorSSNEstCob_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvEstCob_PorSSNPreCon_Interno");

    //        entity.Property(e => e.ExcInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ExcPresHip).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ExcPresPren).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PremCobrEvNoComp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PremCobrVidaNoComp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCoberInvExc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvECIE_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCoberInvExc");

    //        entity.HasIndex(e => e.SsnecieInterno, "SSNEnvECIE_PorSSNECIE_Interno");

    //        entity.HasIndex(e => e.SsnenvEstCobInterno, "SSNEnvECIE_PorSSNEnvEstCob_Interno");

    //        entity.HasIndex(e => e.SsnespInterno, "SSNEnvECIE_PorSSNEsp_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNEnvECIE_PorSSNEstCob_Interno");

    //        entity.HasIndex(e => e.SsntipExcInterno, "SSNEnvECIE_PorSSNTipExc_Interno");

    //        entity.Property(e => e.CodSsn)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CodSSN");
    //        entity.Property(e => e.SsnecieInterno).HasColumnName("SSNECIE_Interno");
    //        entity.Property(e => e.SsnenvEstCobInterno).HasColumnName("SSNEnvEstCob_Interno");
    //        entity.Property(e => e.SsnespInterno).HasColumnName("SSNEsp_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.SsntipExcInterno).HasColumnName("SSNTipExc_Interno");
    //        entity.Property(e => e.TipoExceso)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCoberOtrosMasLoc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvECOMaL_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCoberOtrosMasLoc");

    //        entity.HasIndex(e => e.SsnecomaLInterno, "SSNEnvECOMaL_PorSSNECOMaL_Interno");

    //        entity.HasIndex(e => e.SsnenvEstCobInterno, "SSNEnvECOMaL_PorSSNEnvEstCob_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNEnvECOMaL_PorSSNEstCob_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnecomaLInterno).HasColumnName("SSNECOMaL_Interno");
    //        entity.Property(e => e.SsnenvEstCobInterno).HasColumnName("SSNEnvEstCob_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCoberOtrosMenosDeudasYct>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvECOMDC_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCoberOtrosMenosDeudasYCt");

    //        entity.HasIndex(e => e.SsnecomdcInterno, "SSNEnvECOMDC_PorSSNECOMDC_Interno");

    //        entity.HasIndex(e => e.SsnenvEstCobInterno, "SSNEnvECOMDC_PorSSNEnvEstCob_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNEnvECOMDC_PorSSNEstCob_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnecomdcInterno).HasColumnName("SSNECOMDC_Interno");
    //        entity.Property(e => e.SsnenvEstCobInterno).HasColumnName("SSNEnvEstCob_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCoberOtrosMenosLoc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvECOMeL_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCoberOtrosMenosLoc");

    //        entity.HasIndex(e => e.SsnecomeLInterno, "SSNEnvECOMeL_PorSSNECOMeL_Interno");

    //        entity.HasIndex(e => e.SsnenvEstCobInterno, "SSNEnvECOMeL_PorSSNEnvEstCob_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNEnvECOMeL_PorSSNEstCob_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnecomeLInterno).HasColumnName("SSNECOMeL_Interno");
    //        entity.Property(e => e.SsnenvEstCobInterno).HasColumnName("SSNEnvEstCob_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoCoberPfexc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvECPFE_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoCoberPFExc");

    //        entity.HasIndex(e => e.SsnbanInterno, "SSNEnvECPFE_PorSSNBan_Interno");

    //        entity.HasIndex(e => e.SsnecpfeInterno, "SSNEnvECPFE_PorSSNECPFE_Interno");

    //        entity.HasIndex(e => e.SsnenvEstCobInterno, "SSNEnvECPFE_PorSSNEnvEstCob_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNEnvECPFE_PorSSNEstCob_Interno");

    //        entity.HasIndex(e => e.SsntipExcInterno, "SSNEnvECPFE_PorSSNTipExc_Interno");

    //        entity.Property(e => e.CodBanco)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PremCobrEvNoComp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnbanInterno).HasColumnName("SSNBan_Interno");
    //        entity.Property(e => e.SsnecpfeInterno).HasColumnName("SSNECPFE_Interno");
    //        entity.Property(e => e.SsnenvEstCobInterno).HasColumnName("SSNEnvEstCob_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.SsntipExcInterno).HasColumnName("SSNTipExc_Interno");
    //        entity.Property(e => e.TipoExceso)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEstadoFlujoEfectivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvEsFlEf_PorInterno");

    //        entity.ToTable("SSNEnvioEstadoFlujoEfectivo");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvEsFlEf_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnesFlEfInterno, "SSNEnvEsFlEf_PorSSNEsFlEf_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvEsFlEf_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AportCapRecAcc).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.AportCapSocPart).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CierreEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CobrosDivSocPart).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepreInmYbienesMueblesUso)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("DepreInmYBienesMueblesUso");
    //        entity.Property(e => e.DepreOtrosAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DivPagadosAcc).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.GanOrdEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.GananciaExtraEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpGanDevEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpGanPagadoPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.IniEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.InmBienesMueblesUsoCobrosPagosNetos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ModifSaldosEjerAnt).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrosActCobrosPagosNetos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ResInvValorPatProp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnesFlEfInterno).HasColumnName("SSNEsFlEf_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.VarComprTec).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarCredAsegPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarDeudasAseg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarDeudasInterSeg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarDeudasReasegCoasegPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarInvNetoResFinan).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarOtrCred).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarOtrasDeudas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevCoaseg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevPasivo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevPremAcobrar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("VarPrevPremACobrar");
    //        entity.Property(e => e.VarRevInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarSalReasegCoasegPeriodo).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioEvolucionPn>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvEvoPN_PorInterno");

    //        entity.ToTable("SSNEnvioEvolucionPN");

    //        entity.HasIndex(e => e.SsncoEepnInterno, "SSNEnvEvoPN_PorSSNCoEEPN_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvEvoPN_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnevoPnInterno, "SSNEnvEvoPN_PorSSNEvoPN_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvEvoPN_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AjustesNoCapitalizado).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.AportesNoCapitalizado).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CapitalAccCirculacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CapitalAccEmitir).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OtrasReservas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaAcumulada).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaLegal).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaRevaluoInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsncoEepnInterno).HasColumnName("SSNCoEEPN_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnevoPnInterno).HasColumnName("SSNEvoPN_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioFinanciera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvFin_PorInterno");

    //        entity.ToTable("SSNEnvioFinanciera");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvFin_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnfinInterno, "SSNEnvFin_PorSSNFin_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvFin_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Caja).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpInt).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpValAgregado).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.JuiciosTramiteCierreMes).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Otros).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrosImp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReasegRetroCtaCte).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.RentasVencApagar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("RentasVencAPagar");
    //        entity.Property(e => e.RescatesApagar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("RescatesAPagar");
    //        entity.Property(e => e.ServSociales).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SinLiqPagar).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnfinInterno).HasColumnName("SSNFin_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SuperSegNacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SuperSegSalud).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioFondoFiduciarioEnfermedadesProfesionale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvFFEP_PorInterno");

    //        entity.ToTable("SSNEnvioFondoFiduciarioEnfermedadesProfesionales");

    //        entity.HasIndex(e => e.SsncoFfepInterno, "SSNEnvFFEP_PorSSNCoFFEP_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvFFEP_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnffepInterno, "SSNEnvFFEP_PorSSNFFEP_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvFFEP_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsncoFfepInterno).HasColumnName("SSNCoFFEP_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnffepInterno).HasColumnName("SSNFFEP_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInmueble>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInm_PorInterno");

    //        entity.ToTable("SSNEnvioInmuebles");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNEnvInm_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvInm_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsninmDesInterno, "SSNEnvInm_PorSSNInmDes_Interno");

    //        entity.HasIndex(e => e.SsninmInterno, "SSNEnvInm_PorSSNInm_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNEnvInm_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvInm_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Calle)
    //            .HasMaxLength(80)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoPostal)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DepAcum).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Destino)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Localidad)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NoAdmitido)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Numero)
    //            .HasMaxLength(5)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NumeroCatastral)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PisoDepto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrecioAdquisicion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PrevisionDes).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Provincia)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Restriccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsninmDesInterno).HasColumnName("SSNInmDes_Interno");
    //        entity.Property(e => e.SsninmInterno).HasColumnName("SSNInm_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.UnidadFuncional)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorOrigen).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorTasacion).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInv_PorInterno");

    //        entity.ToTable("SSNEnvioInversion");

    //        entity.HasIndex(e => e.CodigoCompania, "SSNEnvInv_PorCodigoCompania");

    //        entity.HasIndex(e => e.Cronograma, "SSNEnvInv_PorCronograma");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInv_PorSSNInv_Interno");

    //        entity.HasIndex(e => e.TipoEntrega, "SSNEnvInv_PorTipoEntrega");

    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.EnvioOperacion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEntrega)
    //            .HasMaxLength(7)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioInversionCanje>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvCan_PorInterno");

    //        entity.ToTable("SSNEnvioInversionCanje");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvCan_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvCanInterno, "SSNEnvInvCan_PorSSNInvCan_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvCan_PorSSNInv_Interno");

    //        entity.Property(e => e.CantEspeciesA).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantEspeciesB).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacionA)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoAfectacionB)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecieA)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecieB)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaVta).HasColumnName("FechaVTA");
    //        entity.Property(e => e.FechaVtb).HasColumnName("FechaVTB");
    //        entity.Property(e => e.PrecioVta)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioVTA");
    //        entity.Property(e => e.PrecioVtb)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioVTB");
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvCanInterno).HasColumnName("SSNInvCan_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecieA)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoEspecieB)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacionA)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacionB)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioInversionCompra>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvCom_PorInterno");

    //        entity.ToTable("SSNEnvioInversionCompra");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvCom_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvComInterno, "SSNEnvInvCom_PorSSNInvCom_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvCom_PorSSNInv_Interno");

    //        entity.Property(e => e.CantEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrecioCompra).HasColumnType("decimal(8, 2)");
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvComInterno).HasColumnName("SSNInvCom_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioInversionPlazoFijo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvPla_PorInterno");

    //        entity.ToTable("SSNEnvioInversionPlazoFijo");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvPla_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvPlaInterno, "SSNEnvInvPla_PorSSNInvPla_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvPla_PorSSNInv_Interno");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvPlaInterno).HasColumnName("SSNInvPla_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionPlazoFijo20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvPla_PorInterno_20250805");

    //        entity.ToTable("SSNEnvioInversionPlazoFijo_20250805");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvPla_PorSSNEnvInv_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvPlaInterno, "SSNEnvInvPla_PorSSNInvPla_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvPla_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvPlaInterno).HasColumnName("SSNInvPla_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(10, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockCheque>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSCh_PorInterno");

    //        entity.ToTable("SSNEnvioInversionStockCheque");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSCh_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvSchInterno, "SSNEnvInvSCh_PorSSNInvSCh_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSCh_PorSSNInv_Interno");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoCheque)
    //            .HasMaxLength(22)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoSgr)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoSGR");
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSchInterno).HasColumnName("SSNInvSCh_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorAdquisicion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockCheque202507040858>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSCh_PorInterno_202507040858");

    //        entity.ToTable("SSNEnvioInversionStockCheque_202507040858");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSCh_PorSSNEnvInv_Interno_202507040858");

    //        entity.HasIndex(e => e.SsninvSchInterno, "SSNEnvInvSCh_PorSSNInvSCh_Interno_202507040858");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSCh_PorSSNInv_Interno_202507040858");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoCheque)
    //            .HasMaxLength(16)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoSgr)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoSGR");
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSchInterno).HasColumnName("SSNInvSCh_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorAdquisicion).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(10, 2)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockCheque20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSCh_PorInterno_20250805");

    //        entity.ToTable("SSNEnvioInversionStockCheque_20250805");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSCh_PorSSNEnvInv_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvSchInterno, "SSNEnvInvSCh_PorSSNInvSCh_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSCh_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoCheque)
    //            .HasMaxLength(16)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoSgr)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoSGR");
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSchInterno).HasColumnName("SSNInvSCh_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorAdquisicion).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(10, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockInversion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSIn_PorInterno");

    //        entity.ToTable("SSNEnvioInversionStockInversion");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSIn_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvSinInterno, "SSNEnvInvSIn_PorSSNInvSIn_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSIn_PorSSNInv_Interno");

    //        entity.Property(e => e.CantidadDevengadoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantidadPercibidoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorArtRet)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrevisionDesvalorizacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSinInterno).HasColumnName("SSNInvSIn_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorFinanciero).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockInversion202507040858>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSIn_PorInterno_202507040858");

    //        entity.ToTable("SSNEnvioInversionStockInversion_202507040858");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSIn_PorSSNEnvInv_Interno_202507040858");

    //        entity.HasIndex(e => e.SsninvSinInterno, "SSNEnvInvSIn_PorSSNInvSIn_Interno_202507040858");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSIn_PorSSNInv_Interno_202507040858");

    //        entity.Property(e => e.CantidadDevengadoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantidadPercibidoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorArtRet)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrevisionDesvalorizacion).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSinInterno).HasColumnName("SSNInvSIn_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ValorFinanciero).HasColumnType("decimal(14, 2)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockInversion20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSIn_PorInterno_20250805");

    //        entity.ToTable("SSNEnvioInversionStockInversion_20250805");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSIn_PorSSNEnvInv_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvSinInterno, "SSNEnvInvSIn_PorSSNInvSIn_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSIn_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.CantidadDevengadoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantidadPercibidoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorArtRet)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrevisionDesvalorizacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSinInterno).HasColumnName("SSNInvSIn_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorFinanciero).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockPlazoFijo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSPl_PorInterno");

    //        entity.ToTable("SSNEnvioInversionStockPlazoFijo");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSPl_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvSplInterno, "SSNEnvInvSPl_PorSSNInvSPl_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSPl_PorSSNInv_Interno");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSplInterno).HasColumnName("SSNInvSPl_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockPlazoFijo202507040858>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSPl_PorInterno_202507040858");

    //        entity.ToTable("SSNEnvioInversionStockPlazoFijo_202507040858");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSPl_PorSSNEnvInv_Interno_202507040858");

    //        entity.HasIndex(e => e.SsninvSplInterno, "SSNEnvInvSPl_PorSSNInvSPl_Interno_202507040858");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSPl_PorSSNInv_Interno_202507040858");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSplInterno).HasColumnName("SSNInvSPl_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(10, 2)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionStockPlazoFijo20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvSPl_PorInterno_20250805");

    //        entity.ToTable("SSNEnvioInversionStockPlazoFijo_20250805");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvSPl_PorSSNEnvInv_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvSplInterno, "SSNEnvInvSPl_PorSSNInvSPl_Interno_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvSPl_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvSplInterno).HasColumnName("SSNInvSPl_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(10, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioInversionVentum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvInvVen_PorInterno");

    //        entity.ToTable("SSNEnvioInversionVenta");

    //        entity.HasIndex(e => e.SsnenvInvInterno, "SSNEnvInvVen_PorSSNEnvInv_Interno");

    //        entity.HasIndex(e => e.SsninvVenInterno, "SSNEnvInvVen_PorSSNInvVen_Interno");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNEnvInvVen_PorSSNInv_Interno");

    //        entity.Property(e => e.CantEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrecioVenta).HasColumnType("decimal(8, 2)");
    //        entity.Property(e => e.SsnenvInvInterno).HasColumnName("SSNEnvInv_Interno");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.SsninvVenInterno).HasColumnName("SSNInvVen_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioMontoSiniestrosArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvMonSin_PorInterno");

    //        entity.ToTable("SSNEnvioMontoSiniestrosART");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvMonSin_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnmonSinInterno, "SSNEnvMonSin_PorSSNMonSin_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvMonSin_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CantJuicios12m).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PagosJuicios12m).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.RatioJuicioCierreStock).HasColumnType("decimal(7, 6)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnmonSinInterno).HasColumnName("SSNMonSin_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.StockJuiciosPrevio).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioOtrasInversione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvOtrInv_PorInterno");

    //        entity.ToTable("SSNEnvioOtrasInversiones");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNEnvOtrInv_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvOtrInv_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnotrInvInterno, "SSNEnvOtrInv_PorSSNOtrInv_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvOtrInv_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodio)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ExcesoInvSocVinculadas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NoAdmitCalculoCobertura)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NombreEspecie)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PaisExterior)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PevisionDesvalorizacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnotrInvInterno).HasColumnName("SSNOtrInv_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioOtrosActivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvOtrAct_PorInterno");

    //        entity.ToTable("SSNEnvioOtrosActivos");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvOtrAct_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnotAcDeInterno, "SSNEnvOtrAct_PorSSNOtAcDe_Interno");

    //        entity.HasIndex(e => e.SsnotrActInterno, "SSNEnvOtrAct_PorSSNOtrAct_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvOtrAct_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AaantReexpresadas)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("AAAntReexpresadas");
    //        entity.Property(e => e.Altas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Bajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DepsBajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepsPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnotAcDeInterno).HasColumnName("SSNOtAcDe_Interno");
    //        entity.Property(e => e.SsnotrActInterno).HasColumnName("SSNOtrAct_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.VoantReexpresado)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("VOAntReexpresado");
    //    });

    //    modelBuilder.Entity<SsnenvioOtrosCreditosDeudoresVario>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvOCDV_PorInterno");

    //        entity.ToTable("SSNEnvioOtrosCreditosDeudoresVarios");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvOCDV_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnocdvInterno, "SSNEnvOCDV_PorSSNOCDV_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvOCDV_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrevisionIncobrable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnocdvInterno).HasColumnName("SSNOCDV_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioOtrosCreditosPrevIncobrabilidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvOCPI_PorInterno");

    //        entity.ToTable("SSNEnvioOtrosCreditosPrevIncobrabilidad");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvOCPI_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnocpiInterno, "SSNEnvOCPI_PorSSNOCPI_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvOCPI_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnocpiInterno).HasColumnName("SSNOCPI_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnenvioOtrosCreditosPsp>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvOCPSP_PorInterno");

    //        entity.ToTable("SSNEnvioOtrosCreditosPSP");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNEnvOCPSP_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvOCPSP_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNEnvOCPSP_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnocpspInterno, "SSNEnvOCPSP_PorSSNOCPSP_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvOCPSP_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnproSerInterno, "SSNEnvOCPSP_PorSSNProSer_Interno");

    //        entity.HasIndex(e => e.SsntipCueInterno, "SSNEnvOCPSP_PorSSNTipCue_Interno");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(5)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NumeroDeCuenta)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SaldoEnPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoExtracto).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoMonedaOrig).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnocpspInterno).HasColumnName("SSNOCPSP_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnproSerInterno).HasColumnName("SSNProSer_Interno");
    //        entity.Property(e => e.SsntipCueInterno).HasColumnName("SSNTipCue_Interno");
    //        entity.Property(e => e.TipoDeCuenta)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioPasivoGlobalArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvPasGlo_PorInterno");

    //        entity.ToTable("SSNEnvioPasivoGlobalART");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvPasGlo_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnpasGloInterno, "SSNEnvPasGlo_PorSSNPasGlo_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvPasGlo_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CantJuiciosAbiertosBalance).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CantJuiciosAbiertosConPagos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaPasivoGlobal).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaValJudicial).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PagosJuiciosAbiertos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnpasGloInterno).HasColumnName("SSNPasGlo_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioPasivoReclamacionesJudicialesArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvPaReJu_PorInterno");

    //        entity.ToTable("SSNEnvioPasivoReclamacionesJudicialesART");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvPaReJu_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnpaReJuInterno, "SSNEnvPaReJu_PorSSNPaReJu_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvPaReJu_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CantTotalCasos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaBruta).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaNeta).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnpaReJuInterno).HasColumnName("SSNPaReJu_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioPasivosMonedaExtranjera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvPaMoEx_PorInterno");

    //        entity.ToTable("SSNEnvioPasivosMonedaExtranjera");

    //        entity.HasIndex(e => e.SsncpmeInterno, "SSNEnvPaMoEx_PorSSNCPME_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvPaMoEx_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNEnvPaMoEx_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpaMoExInterno, "SSNEnvPaMoEx_PorSSNPaMoEx_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvPaMoEx_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnsubRamInterno, "SSNEnvPaMoEx_PorSSNSubRam_Interno");

    //        entity.Property(e => e.ConceptoPcu)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("ConceptoPCU");
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PlanEs)
    //            .HasMaxLength(30)
    //            .IsUnicode(false)
    //            .HasColumnName("PlanES");
    //        entity.Property(e => e.SaldoMonedaOri).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsncpmeInterno).HasColumnName("SSNCPME_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpaMoExInterno).HasColumnName("SSNPaMoEx_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnsubRamInterno).HasColumnName("SSNSubRam_Interno");
    //        entity.Property(e => e.SubRamo)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioPremiosCobrarRa>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvPrCoRA_PorInterno");

    //        entity.ToTable("SSNEnvioPremiosCobrarRA");

    //        entity.HasIndex(e => e.SsnaseInterno, "SSNEnvPrCoRA_PorSSNAse_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvPrCoRA_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnprCoRaInterno, "SSNEnvPrCoRA_PorSSNPrCoRA_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvPrCoRA_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AsegCedente)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DeudasAsegRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("DeudasAsegRA");
    //        entity.Property(e => e.IntAdevRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("IntADevRA");
    //        entity.Property(e => e.PremiosAcobRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("PremiosACobRA");
    //        entity.Property(e => e.PrevIncobRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("PrevIncobRA");
    //        entity.Property(e => e.SsnaseInterno).HasColumnName("SSNAse_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnprCoRaInterno).HasColumnName("SSNPrCoRA_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioPresentacionesContable>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvPreCon_PorInterno");

    //        entity.ToTable("SSNEnvioPresentacionesContables");

    //        entity.HasIndex(e => e.CodigoCompania, "SSNEnvPreCon_PorCodigoCompania");

    //        entity.HasIndex(e => e.Cronograma, "SSNEnvPreCon_PorCronograma");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvPreCon_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.TipoEntrega, "SSNEnvPreCon_PorTipoEntrega");

    //        entity.Property(e => e.CodigoCompania)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.EnvioOperacion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.TipoEntrega)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioProveedoresServiciosPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvPSP_PorInterno");

    //        entity.ToTable("SSNEnvioProveedoresServiciosPagos");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNEnvPSP_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvPSP_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNEnvPSP_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpspInterno, "SSNEnvPSP_PorSSNPSP_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvPSP_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnproSerInterno, "SSNEnvPSP_PorSSNProSer_Interno");

    //        entity.HasIndex(e => e.SsntipCueInterno, "SSNEnvPSP_PorSSNTipCue_Interno");

    //        entity.Property(e => e.CodigoAfectacionp)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Codigop)
    //            .HasMaxLength(5)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Monedap)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NumeroDeCuenta)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SaldoEnPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoExtracto).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoMonedaOrig).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnproSerInterno).HasColumnName("SSNProSer_Interno");
    //        entity.Property(e => e.SsnpspInterno).HasColumnName("SSNPSP_Interno");
    //        entity.Property(e => e.SsntipCueInterno).HasColumnName("SSNTipCue_Interno");
    //        entity.Property(e => e.TipoDeCuentap)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnenvioReaseguro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvRea_PorInterno");

    //        entity.ToTable("SSNEnvioReaseguros");

    //        entity.HasIndex(e => e.SsnaseInterno, "SSNEnvRea_PorSSNAse_Interno");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvRea_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvRea_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnreaInterno, "SSNEnvRea_PorSSNRea_Interno");

    //        entity.HasIndex(e => e.SsntipCesInterno, "SSNEnvRea_PorSSNTipCes_Interno");

    //        entity.Property(e => e.Compania)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CuentaCorrienteAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CuentaCorrientePas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepGarantiaAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepoGarantiaPas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MindepAdevengar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("MindepADevengar");
    //        entity.Property(e => e.OtrosConceptosAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrosConceptosPas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PrevisionIncobrable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PrimaReinstalacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReasegCoaseg)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SiniestrosPenCargoReaseg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnaseInterno).HasColumnName("SSNAse_Interno");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnreaInterno).HasColumnName("SSNRea_Interno");
    //        entity.Property(e => e.SsntipCesInterno).HasColumnName("SSNTipCes_Interno");
    //    });

    //    modelBuilder.Entity<SsnenvioReservaJuiciosFuturosArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEnvReJuFu_PorInterno");

    //        entity.ToTable("SSNEnvioReservaJuiciosFuturosART");

    //        entity.HasIndex(e => e.SsnenvPreConInterno, "SSNEnvReJuFu_PorSSNEnvPreCon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEnvReJuFu_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnreJuFuInterno, "SSNEnvReJuFu_PorSSNReJuFu_Interno");

    //        entity.Property(e => e.CapitasCierre).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaPorContrato).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PorcentajeUtil).HasColumnType("decimal(7, 6)");
    //        entity.Property(e => e.SsnenvPreConInterno).HasColumnName("SSNEnvPreCon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnreJuFuInterno).HasColumnName("SSNReJuFu_Interno");
    //    });

    //    modelBuilder.Entity<Ssnespecy>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEsp_PorInterno");

    //        entity.ToTable("SSNEspecies");

    //        entity.HasIndex(e => e.Codigo, "SSNEsp_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnestadoCapitalesMinimo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEsCaMi_PorInterno");

    //        entity.ToTable("SSNEstadoCapitalesMinimos");

    //        entity.HasIndex(e => e.SsncmInterno, "SSNEsCaMi_PorSSNCM_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEsCaMi_PorSSNPreCon_Interno");

    //        entity.Property(e => e.SsncmInterno).HasColumnName("SSNCM_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnestadoCober>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEstCob_PorInterno");

    //        entity.ToTable("SSNEstadoCober");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEstCob_PorSSNPreCon_Interno");

    //        entity.Property(e => e.ExcInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ExcPresHip).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ExcPresPren).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PremCobrEvNoComp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PremCobrVidaNoComp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnestadoCoberInvExc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNECIE_PorInterno");

    //        entity.ToTable("SSNEstadoCoberInvExc");

    //        entity.HasIndex(e => e.SsnespInterno, "SSNECIE_PorSSNEsp_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNECIE_PorSSNEstCob_Interno");

    //        entity.HasIndex(e => e.SsntipExcInterno, "SSNECIE_PorSSNTipExc_Interno");

    //        entity.Property(e => e.SsnespInterno).HasColumnName("SSNEsp_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.SsntipExcInterno).HasColumnName("SSNTipExc_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnestadoCoberOtrosMasLoc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNECOMaL_PorInterno");

    //        entity.ToTable("SSNEstadoCoberOtrosMasLoc");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNECOMaL_PorSSNEstCob_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnestadoCoberOtrosMenosDeudasYct>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNECOMDC_PorInterno");

    //        entity.ToTable("SSNEstadoCoberOtrosMenosDeudasYCt");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNECOMDC_PorSSNEstCob_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnestadoCoberOtrosMenosLoc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNECOMeL_PorInterno");

    //        entity.ToTable("SSNEstadoCoberOtrosMenosLoc");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNECOMeL_PorSSNEstCob_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnestadoCoberPfexc>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNECPFE_PorInterno");

    //        entity.ToTable("SSNEstadoCoberPFExc");

    //        entity.HasIndex(e => e.SsnbanInterno, "SSNECPFE_PorSSNBan_Interno");

    //        entity.HasIndex(e => e.SsnestCobInterno, "SSNECPFE_PorSSNEstCob_Interno");

    //        entity.HasIndex(e => e.SsntipExcInterno, "SSNECPFE_PorSSNTipExc_Interno");

    //        entity.Property(e => e.PremCobrEvNoComp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnbanInterno).HasColumnName("SSNBan_Interno");
    //        entity.Property(e => e.SsnestCobInterno).HasColumnName("SSNEstCob_Interno");
    //        entity.Property(e => e.SsntipExcInterno).HasColumnName("SSNTipExc_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnestadoFlujoEfectivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEsFlEf_PorInterno");

    //        entity.ToTable("SSNEstadoFlujoEfectivo");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEsFlEf_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AportCapRecAcc).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.AportCapSocPart).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CierreEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CobrosDivSocPart).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepreInmYbienesMueblesUso)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("DepreInmYBienesMueblesUso");
    //        entity.Property(e => e.DepreOtrosAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DivPagadosAcc).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.GanOrdEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.GananciaExtraEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpGanDevEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpGanPagadoPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.IniEjer).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.InmBienesMueblesUsoCobrosPagosNetos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ModifSaldosEjerAnt).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrosActCobrosPagosNetos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ResInvValorPatProp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.VarComprTec).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarCredAsegPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarDeudasAseg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarDeudasInterSeg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarDeudasReasegCoasegPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarInvNetoResFinan).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarOtrCred).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarOtrasDeudas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevCoaseg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevPasivo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarPrevPremAcobrar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("VarPrevPremACobrar");
    //        entity.Property(e => e.VarRevInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.VarSalReasegCoasegPeriodo).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnevolucionPn>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNEvoPN_PorInterno");

    //        entity.ToTable("SSNEvolucionPN");

    //        entity.HasIndex(e => e.SsncoEepnInterno, "SSNEvoPN_PorSSNCoEEPN_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNEvoPN_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AjustesNoCapitalizado).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.AportesNoCapitalizado).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CapitalAccCirculacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CapitalAccEmitir).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrasReservas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaAcumulada).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaLegal).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaRevaluoInm).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsncoEepnInterno).HasColumnName("SSNCoEEPN_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<Ssnfinanciera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNFin_PorInterno");

    //        entity.ToTable("SSNFinanciera");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNFin_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Caja).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpInt).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ImpValAgregado).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.JuiciosTramiteCierreMes).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Otros).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrosImp).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReasegRetroCtaCte).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.RentasVencApagar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("RentasVencAPagar");
    //        entity.Property(e => e.RescatesApagar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("RescatesAPagar");
    //        entity.Property(e => e.ServSociales).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SinLiqPagar).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SuperSegNacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SuperSegSalud).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnfondoFiduciarioEnfermedadesProfesionale>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNFFEP_PorInterno");

    //        entity.ToTable("SSNFondoFiduciarioEnfermedadesProfesionales");

    //        entity.HasIndex(e => e.SsncoFfepInterno, "SSNFFEP_PorSSNCoFFEP_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNFFEP_PorSSNPreCon_Interno");

    //        entity.Property(e => e.SsncoFfepInterno).HasColumnName("SSNCoFFEP_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<Ssninmueble>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInm_PorInterno");

    //        entity.ToTable("SSNInmuebles");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNInm_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsninmDesInterno, "SSNInm_PorSSNInmDes_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNInm_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNInm_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Calle)
    //            .HasMaxLength(80)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoPostal)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DepAcum).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Localidad)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NoAdmitido)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Numero)
    //            .HasMaxLength(5)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NumeroCatastral)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PisoDepto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrecioAdquisicion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PrevisionDes).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Provincia)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Restriccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsninmDesInterno).HasColumnName("SSNInmDes_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.UnidadFuncional)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorOrigen).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorTasacion).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsninmuebleDestino>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInmDes_PorInterno");

    //        entity.ToTable("SSNInmuebleDestinos");

    //        entity.HasIndex(e => e.Codigo, "SSNInmDes_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Detalle)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Ssninversion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInv_PorInterno");

    //        entity.ToTable("SSNInversion");

    //        entity.HasIndex(e => new { e.TipoEntrega, e.Cronograma, e.CodigoCompania }, "SSNInv_PorClaveUnica").IsUnique();

    //        entity.HasIndex(e => e.CodigoCompania, "SSNInv_PorCodigoCompania");

    //        entity.HasIndex(e => e.Cronograma, "SSNInv_PorCronograma");

    //        entity.HasIndex(e => e.TipoEntrega, "SSNInv_PorTipoEntrega");

    //        entity.Property(e => e.TipoEntrega)
    //            .HasMaxLength(7)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsninversionCanje>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvCan_PorInterno");

    //        entity.ToTable("SSNInversionCanje");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvCan_PorSSNInv_Interno");

    //        entity.Property(e => e.CantEspeciesA).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantEspeciesB).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacionA)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoAfectacionB)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecieA)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecieB)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaVta).HasColumnName("FechaVTA");
    //        entity.Property(e => e.FechaVtb).HasColumnName("FechaVTB");
    //        entity.Property(e => e.PrecioVta)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioVTA");
    //        entity.Property(e => e.PrecioVtb)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioVTB");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecieA)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoEspecieB)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacionA)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacionB)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsninversionCompra>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvCom_PorInterno");

    //        entity.ToTable("SSNInversionCompra");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvCom_PorSSNInv_Interno");

    //        entity.Property(e => e.CantEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrecioCompra).HasColumnType("decimal(8, 2)");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsninversionPlazoFijo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvPla_PorInterno");

    //        entity.ToTable("SSNInversionPlazoFijo");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvPla_PorSSNInv_Interno");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionPlazoFijo20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvPla_PorInterno_20250805");

    //        entity.ToTable("SSNInversionPlazoFijo_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvPla_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(10, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionStockCheque>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSCh_PorInterno");

    //        entity.ToTable("SSNInversionStockCheque");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSCh_PorSSNInv_Interno");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoCheque)
    //            .HasMaxLength(22)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoSgr)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoSGR");
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorAdquisicion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionStockCheque202507040858>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSCh_PorInterno_202507040858");

    //        entity.ToTable("SSNInversionStockCheque_202507040858");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSCh_PorSSNInv_Interno_202507040858");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoCheque)
    //            .HasMaxLength(16)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoSgr)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoSGR");
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorAdquisicion).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(10, 2)");
    //    });

    //    modelBuilder.Entity<SsninversionStockCheque20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSCh_PorInterno_20250805");

    //        entity.ToTable("SSNInversionStockCheque_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSCh_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoCheque)
    //            .HasMaxLength(16)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoSgr)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("CodigoSGR");
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorAdquisicion).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(10, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionStockInversion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSIn_PorInterno");

    //        entity.ToTable("SSNInversionStockInversion");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSIn_PorSSNInv_Interno");

    //        entity.Property(e => e.CantidadDevengadoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantidadPercibidoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorArtRet)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrevisionDesvalorizacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorFinanciero).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionStockInversion202507040858>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSIn_PorInterno_202507040858");

    //        entity.ToTable("SSNInversionStockInversion_202507040858");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSIn_PorSSNInv_Interno_202507040858");

    //        entity.Property(e => e.CantidadDevengadoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantidadPercibidoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorArtRet)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrevisionDesvalorizacion).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ValorFinanciero).HasColumnType("decimal(14, 2)");
    //    });

    //    modelBuilder.Entity<SsninversionStockInversion20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSIn_PorInterno_20250805");

    //        entity.ToTable("SSNInversionStockInversion_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSIn_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.CantidadDevengadoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CantidadPercibidoEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorArtRet)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrevisionDesvalorizacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorFinanciero).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionStockPlazoFijo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSPl_PorInterno");

    //        entity.ToTable("SSNInversionStockPlazoFijo");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSPl_PorSSNInv_Interno");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionStockPlazoFijo202507040858>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSPl_PorInterno_202507040858");

    //        entity.ToTable("SSNInversionStockPlazoFijo_202507040858");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSPl_PorSSNInv_Interno_202507040858");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 2)");
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(10, 2)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(10, 2)");
    //    });

    //    modelBuilder.Entity<SsninversionStockPlazoFijo20250805>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvSPl_PorInterno_20250805");

    //        entity.ToTable("SSNInversionStockPlazoFijo_20250805");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvSPl_PorSSNInv_Interno_20250805");

    //        entity.Property(e => e.Bic)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("BIC");
    //        entity.Property(e => e.Cdf)
    //            .HasMaxLength(20)
    //            .IsUnicode(false)
    //            .HasColumnName("CDF");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoTitulo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Moneda)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.Tasa).HasColumnType("decimal(5, 3)");
    //        entity.Property(e => e.TipoPf)
    //            .HasMaxLength(3)
    //            .IsUnicode(false)
    //            .HasColumnName("TipoPF");
    //        entity.Property(e => e.TipoTasa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TituloDeuda)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominalNacional).HasColumnType("decimal(10, 0)");
    //        entity.Property(e => e.ValorNominalOrigen).HasColumnType("decimal(10, 0)");
    //    });

    //    modelBuilder.Entity<SsninversionVentum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNInvVen_PorInterno");

    //        entity.ToTable("SSNInversionVenta");

    //        entity.HasIndex(e => e.SsninvInterno, "SSNInvVen_PorSSNInv_Interno");

    //        entity.Property(e => e.CantEspecies).HasColumnType("decimal(20, 6)");
    //        entity.Property(e => e.CodigoAfectacion)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoEspecie)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaPaseVt).HasColumnName("FechaPaseVT");
    //        entity.Property(e => e.PrecioPaseVt)
    //            .HasColumnType("decimal(8, 2)")
    //            .HasColumnName("PrecioPaseVT");
    //        entity.Property(e => e.PrecioVenta).HasColumnType("decimal(8, 2)");
    //        entity.Property(e => e.SsninvInterno).HasColumnName("SSNInv_Interno");
    //        entity.Property(e => e.TipoEspecie)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoValuacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Ssnmonedum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNMon_PorInterno");

    //        entity.ToTable("SSNMoneda");

    //        entity.HasIndex(e => e.Codigo, "SSNMon_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodigoPais)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnmontoSiniestrosArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNMonSin_PorInterno");

    //        entity.ToTable("SSNMontoSiniestrosART");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNMonSin_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CantJuicios12m).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PagosJuicios12m).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.RatioJuicioCierreStock).HasColumnType("decimal(7, 6)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.StockJuiciosPrevio).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnotrasInversione>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNOtrInv_PorInterno");

    //        entity.ToTable("SSNOtrasInversiones");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNOtrInv_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNOtrInv_PorSSNPreCon_Interno");

    //        entity.Property(e => e.ConCotizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmisorGrupoEconomico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnCustodio)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ExcesoInvSocVinculadas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.LibreDisponibilidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NoAdmitCalculoCobertura)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NombreEspecie)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PaisExterior)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.PevisionDesvalorizacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ValorNominal).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnotrosActivo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNOtrAct_PorInterno");

    //        entity.ToTable("SSNOtrosActivos");

    //        entity.HasIndex(e => e.SsnotAcDeInterno, "SSNOtrAct_PorSSNOtAcDe_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNOtrAct_PorSSNPreCon_Interno");

    //        entity.Property(e => e.AaantReexpresadas)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("AAAntReexpresadas");
    //        entity.Property(e => e.Altas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.Bajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepsBajas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepsPeriodo).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnotAcDeInterno).HasColumnName("SSNOtAcDe_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.VoantReexpresado)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("VOAntReexpresado");
    //    });

    //    modelBuilder.Entity<SsnotrosActivosDef>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNOtAcDe_PorInterno");

    //        entity.ToTable("SSNOtrosActivosDef");

    //        entity.HasIndex(e => e.Codigo, "SSNOtAcDe_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnotrosCreditosDeudoresVario>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNOCDV_PorInterno");

    //        entity.ToTable("SSNOtrosCreditosDeudoresVarios");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNOCDV_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrevisionIncobrable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnotrosCreditosPrevIncobrabilidad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNOCPI_PorInterno");

    //        entity.ToTable("SSNOtrosCreditosPrevIncobrabilidad");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNOCPI_PorSSNPreCon_Interno");

    //        entity.Property(e => e.Concepto)
    //            .HasMaxLength(60)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.ValorContable).HasColumnType("decimal(14, 0)");
    //    });

    //    modelBuilder.Entity<SsnotrosCreditosPsp>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNOCPSP_PorInterno");

    //        entity.ToTable("SSNOtrosCreditosPSP");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNOCPSP_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNOCPSP_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNOCPSP_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnproSerInterno, "SSNOCPSP_PorSSNProSer_Interno");

    //        entity.HasIndex(e => e.SsntipCueInterno, "SSNOCPSP_PorSSNTipCue_Interno");

    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NumeroDeCuenta)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SaldoEnPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoExtracto).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoMonedaOrig).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnproSerInterno).HasColumnName("SSNProSer_Interno");
    //        entity.Property(e => e.SsntipCueInterno).HasColumnName("SSNTipCue_Interno");
    //    });

    //    modelBuilder.Entity<SsnpasivoGlobalArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPasGlo_PorInterno");

    //        entity.ToTable("SSNPasivoGlobalART");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNPasGlo_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CantJuiciosAbiertosBalance).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CantJuiciosAbiertosConPagos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaPasivoGlobal).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaValJudicial).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PagosJuiciosAbiertos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnpasivoReclamacionesJudicialesArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPaReJu_PorInterno");

    //        entity.ToTable("SSNPasivoReclamacionesJudicialesART");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNPaReJu_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CantTotalCasos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaBruta).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.ReservaNeta).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnpasivosMonedaExtranjera>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPaMoEx_PorInterno");

    //        entity.ToTable("SSNPasivosMonedaExtranjera");

    //        entity.HasIndex(e => e.SsncpmeInterno, "SSNPaMoEx_PorSSNCPME_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNPaMoEx_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNPaMoEx_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnsubRamInterno, "SSNPaMoEx_PorSSNSubRam_Interno");

    //        entity.Property(e => e.PlanEs)
    //            .HasMaxLength(30)
    //            .IsUnicode(false)
    //            .HasColumnName("PlanES");
    //        entity.Property(e => e.SaldoMonedaOri).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsncpmeInterno).HasColumnName("SSNCPME_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnsubRamInterno).HasColumnName("SSNSubRam_Interno");
    //    });

    //    modelBuilder.Entity<SsnplanCuenta>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPlaCue_PorInterno");

    //        entity.ToTable("SSNPlanCuentas");

    //        entity.HasIndex(e => e.Codigo, "SSNPlaCue_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(22)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Imputable)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ImputableObligatorio)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnpremiosCobrarRa>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPrCoRA_PorInterno");

    //        entity.ToTable("SSNPremiosCobrarRA");

    //        entity.HasIndex(e => e.SsnaseInterno, "SSNPrCoRA_PorSSNAse_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNPrCoRA_PorSSNPreCon_Interno");

    //        entity.Property(e => e.DeudasAsegRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("DeudasAsegRA");
    //        entity.Property(e => e.IntAdevRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("IntADevRA");
    //        entity.Property(e => e.PremiosAcobRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("PremiosACobRA");
    //        entity.Property(e => e.PrevIncobRa)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("PrevIncobRA");
    //        entity.Property(e => e.SsnaseInterno).HasColumnName("SSNAse_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnpresentacionesContable>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPreCon_PorInterno");

    //        entity.ToTable("SSNPresentacionesContables");

    //        entity.HasIndex(e => e.CodigoCompania, "SSNPreCon_PorCodigoCompania");

    //        entity.HasIndex(e => e.Cronograma, "SSNPreCon_PorCronograma");

    //        entity.HasIndex(e => e.TipoEntrega, "SSNPreCon_PorTipoEntrega");

    //        entity.Property(e => e.CodigoCompania)
    //            .HasMaxLength(4)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoEntrega)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnproveedorServicio>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNProSer_PorInterno");

    //        entity.ToTable("SSNProveedorServicio");

    //        entity.HasIndex(e => e.Codigo, "SSNProSer_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(5)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsnproveedoresServiciosPago>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNPSP_PorInterno");

    //        entity.ToTable("SSNProveedoresServiciosPagos");

    //        entity.HasIndex(e => e.SsnafeInterno, "SSNPSP_PorSSNAfe_Interno");

    //        entity.HasIndex(e => e.SsnmonInterno, "SSNPSP_PorSSNMon_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNPSP_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsnproSerInterno, "SSNPSP_PorSSNProSer_Interno");

    //        entity.HasIndex(e => e.SsntipCueInterno, "SSNPSP_PorSSNTipCue_Interno");

    //        entity.Property(e => e.Financiera)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NumeroDeCuenta)
    //            .HasMaxLength(30)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SaldoEnPesos).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoExtracto).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SaldoMonedaOrig).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnafeInterno).HasColumnName("SSNAfe_Interno");
    //        entity.Property(e => e.SsnmonInterno).HasColumnName("SSNMon_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsnproSerInterno).HasColumnName("SSNProSer_Interno");
    //        entity.Property(e => e.SsntipCueInterno).HasColumnName("SSNTipCue_Interno");
    //    });

    //    modelBuilder.Entity<Ssnreaseguro>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNRea_PorInterno");

    //        entity.ToTable("SSNReaseguros");

    //        entity.HasIndex(e => e.SsnaseInterno, "SSNRea_PorSSNAse_Interno");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNRea_PorSSNPreCon_Interno");

    //        entity.HasIndex(e => e.SsntipCesInterno, "SSNRea_PorSSNTipCes_Interno");

    //        entity.Property(e => e.CuentaCorrienteAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.CuentaCorrientePas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepGarantiaAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.DepoGarantiaPas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MindepAdevengar)
    //            .HasColumnType("decimal(14, 0)")
    //            .HasColumnName("MindepADevengar");
    //        entity.Property(e => e.OtrosConceptosAct).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.OtrosConceptosPas).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PrevisionIncobrable).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PrimaReinstalacion).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SiniestrosPenCargoReaseg).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.SsnaseInterno).HasColumnName("SSNAse_Interno");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //        entity.Property(e => e.SsntipCesInterno).HasColumnName("SSNTipCes_Interno");
    //    });

    //    modelBuilder.Entity<SsnreservaJuiciosFuturosArt>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNReJuFu_PorInterno");

    //        entity.ToTable("SSNReservaJuiciosFuturosART");

    //        entity.HasIndex(e => e.SsnpreConInterno, "SSNReJuFu_PorSSNPreCon_Interno");

    //        entity.Property(e => e.CapitasCierre).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.MontoReservaPorContrato).HasColumnType("decimal(14, 0)");
    //        entity.Property(e => e.PorcentajeUtil).HasColumnType("decimal(7, 6)");
    //        entity.Property(e => e.SsnpreConInterno).HasColumnName("SSNPreCon_Interno");
    //    });

    //    modelBuilder.Entity<SsnsubRamo>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNSubRam_PorInterno");

    //        entity.ToTable("SSNSubRamos");

    //        entity.HasIndex(e => e.Codigo, "SSNSubRam_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(8)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Ramo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SubRamo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsntipoCesion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNTipCes_PorInterno");

    //        entity.ToTable("SSNTipoCesion");

    //        entity.HasIndex(e => e.Codigo, "SSNTipCes_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsntipoCuentum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNTipCue_PorInterno");

    //        entity.ToTable("SSNTipoCuenta");

    //        entity.HasIndex(e => e.Codigo, "SSNTipCue_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SsntipoExceso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SSNTipExc_PorInterno");

    //        entity.ToTable("SSNTipoExceso");

    //        entity.HasIndex(e => e.Codigo, "SSNTipExc_PorCodigo");

    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccActividad>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Act_PorInterno");

    //        entity.ToTable("SVCC_Actividad");

    //        entity.HasIndex(e => e.IdPuestoDeclarado, "SVCC_Act_PorIdPuestoDeclarado");

    //        entity.HasIndex(e => e.IdSectorDeclarado, "SVCC_Act_PorIdSectorDeclarado");

    //        entity.HasIndex(e => e.IdSustanciaDeclarada, "SVCC_Act_PorIdSustanciaDeclarada");

    //        entity.HasIndex(e => e.Permanente, "SVCC_Act_PorPermanente");

    //        entity.HasIndex(e => e.PuestoInterno, "SVCC_Act_PorPuestoInterno");

    //        entity.HasIndex(e => e.SectorInterno, "SVCC_Act_PorSectorInterno");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_Act_PorSustanciaInterno");

    //        entity.HasIndex(e => e.TrabajadorInterno, "SVCC_Act_PorTrabajadorInterno");
    //    });

    //    modelBuilder.Entity<SvccActividad202504070946>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Act_PorInterno_202504070946");

    //        entity.ToTable("SVCC_Actividad_202504070946");

    //        entity.HasIndex(e => e.IdPuestoDeclarado, "SVCC_Act_PorIdPuestoDeclarado_202504070946");

    //        entity.HasIndex(e => e.IdSectorDeclarado, "SVCC_Act_PorIdSectorDeclarado_202504070946");

    //        entity.HasIndex(e => e.IdSustanciaDeclarada, "SVCC_Act_PorIdSustanciaDeclarada_202504070946");

    //        entity.HasIndex(e => e.Permanente, "SVCC_Act_PorPermanente_202504070946");

    //        entity.HasIndex(e => e.TrabajadorInterno, "SVCC_Act_PorTrabajadorInterno_202504070946");
    //    });

    //    modelBuilder.Entity<SvccComprador>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Com_PorInterno");

    //        entity.ToTable("SVCC_Comprador");

    //        entity.HasIndex(e => e.Cuit, "SVCC_Com_PorCuit");

    //        entity.HasIndex(e => e.NombreComercial, "SVCC_Com_PorNombreComercial");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_Com_PorSustanciaInterno");

    //        entity.Property(e => e.NombreComercial)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccContratista202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Con_PorInterno_202503281516");

    //        entity.ToTable("SVCC_Contratista_202503281516");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Con_PorEstablecimientoDeclaradoInterno_202503281516");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //    });

    //    modelBuilder.Entity<SvccContratistum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Con_PorInterno");

    //        entity.ToTable("SVCC_Contratista");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Con_PorEstablecimientoDeclaradoInterno");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //    });

    //    modelBuilder.Entity<SvccDosimetrium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Dos_PorInterno");

    //        entity.ToTable("SVCC_Dosimetria");

    //        entity.HasIndex(e => e.CantidadDePersonal, "SVCC_Dos_PorCantidadDePersonal");

    //        entity.HasIndex(e => e.CuitResponsable, "SVCC_Dos_PorCuitResponsable");

    //        entity.HasIndex(e => e.EquipoRadiologicoInterno, "SVCC_Dos_PorEquipoRadiologicoInterno");

    //        entity.HasIndex(e => e.IdMetodoDosimetria, "SVCC_Dos_PorIdMetodoDosimetria");

    //        entity.HasIndex(e => e.IdTipoDosimetria, "SVCC_Dos_PorIdTipoDosimetria");
    //    });

    //    modelBuilder.Entity<SvccElementoProteccion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_ElePro_PorInterno");

    //        entity.ToTable("SVCC_ElementoProteccion");

    //        entity.HasIndex(e => e.IdElementoDeProteccion, "SVCC_ElePro_PorIdElementoDeProteccion");

    //        entity.HasIndex(e => e.PuestoAfectadoInterno, "SVCC_ElePro_PorPuestoAfectadoInterno");
    //    });

    //    modelBuilder.Entity<SvccEmpresaTercerizada202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EmpTer_PorInterno_202503281516");

    //        entity.ToTable("SVCC_EmpresaTercerizada_202503281516");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_EmpTer_PorPresentacionInterno_202503281516");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_EmpTer_PorRefEmpInterno_202503281516");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //    });

    //    modelBuilder.Entity<SvccEmpresaTercerizadum>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EmpTer_PorInterno");

    //        entity.ToTable("SVCC_EmpresaTercerizada");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_EmpTer_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_EmpTer_PorPresentacionInterno");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //    });

    //    modelBuilder.Entity<SvccEncargadoProteccion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EncPro_PorInterno");

    //        entity.ToTable("SVCC_EncargadoProteccion");

    //        entity.HasIndex(e => e.Cuil, "SVCC_EncPro_PorCuil");

    //        entity.HasIndex(e => e.EquipoRadiologicoInterno, "SVCC_EncPro_PorEquipoRadiologicoInterno");

    //        entity.HasIndex(e => e.MatriculaProfesional, "SVCC_EncPro_PorMatriculaProfesional");

    //        entity.HasIndex(e => e.NroHabilitacion, "SVCC_EncPro_PorNroHabilitacion");

    //        entity.HasIndex(e => e.TituloProfesional, "SVCC_EncPro_PorTituloProfesional");

    //        entity.Property(e => e.MatriculaProfesional)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NroHabilitacion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TituloProfesional)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccEquipoRadiologico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EquRad_PorInterno");

    //        entity.ToTable("SVCC_EquipoRadiologico");

    //        entity.HasIndex(e => e.Actividad, "SVCC_EquRad_PorActividad");

    //        entity.HasIndex(e => e.IdCaracteristicaEquipo, "SVCC_EquRad_PorIdCaracteristicaEquipo");

    //        entity.HasIndex(e => e.IdTipoEquipo, "SVCC_EquRad_PorIdTipoEquipo");

    //        entity.HasIndex(e => e.IdTipoFuente, "SVCC_EquRad_PorIdTipoFuente");

    //        entity.HasIndex(e => e.IdTipoRadiacion, "SVCC_EquRad_PorIdTipoRadiacion");

    //        entity.HasIndex(e => e.Marca, "SVCC_EquRad_PorMarca");

    //        entity.HasIndex(e => e.MetodoProcesamiento, "SVCC_EquRad_PorMetodoProcesamiento");

    //        entity.HasIndex(e => e.Modelo, "SVCC_EquRad_PorModelo");

    //        entity.HasIndex(e => e.ProcesamientoImagenes, "SVCC_EquRad_PorProcesamientoImagenes");

    //        entity.HasIndex(e => e.RadioisotopoFuente, "SVCC_EquRad_PorRadioisotopoFuente");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_EquRad_PorSustanciaInterno");

    //        entity.Property(e => e.Actividad)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Marca)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Modelo)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PotenciaEquipoKvp).HasColumnName("PotenciaEquipoKVP");
    //        entity.Property(e => e.RadioisotopoFuente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccEstablecimientoDeclarado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EstDec_PorInterno");

    //        entity.ToTable("SVCC_EstablecimientoDeclarado");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_EstDec_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_EstDec_PorPresentacionInterno");

    //        entity.Property(e => e.DescripcionActividad)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Mail)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(25)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccEstablecimientoDeclarado202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EstDec_PorInterno_202503281516");

    //        entity.ToTable("SVCC_EstablecimientoDeclarado_202503281516");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_EstDec_PorPresentacionInterno_202503281516");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_EstDec_PorRefEmpInterno_202503281516");

    //        entity.Property(e => e.DescripcionActividad)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Mail)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(25)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccEstudioAmbiental>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EstAmb_PorInterno");

    //        entity.ToTable("SVCC_EstudioAmbiental");

    //        entity.HasIndex(e => e.CantidadFrecuencia, "SVCC_EstAmb_PorCantidadFrecuencia");

    //        entity.HasIndex(e => e.IdUnidadFrecuencia, "SVCC_EstAmb_PorIdUnidadFrecuencia");

    //        entity.HasIndex(e => e.MetodologiaEmpleada, "SVCC_EstAmb_PorMetodologiaEmpleada");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_EstAmb_PorSustanciaInterno");

    //        entity.Property(e => e.MetodologiaEmpleada)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccEstudioBiologico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_EstBio_PorInterno");

    //        entity.ToTable("SVCC_EstudioBiologico");

    //        entity.HasIndex(e => e.AnalisisEstudiosComplementacion, "SVCC_EstBio_PorAnalisisEstudiosComplementacion");

    //        entity.HasIndex(e => e.CantidadFrecuencia, "SVCC_EstBio_PorCantidadFrecuencia");

    //        entity.HasIndex(e => e.IdUnidadFrecuencia, "SVCC_EstBio_PorIdUnidadFrecuencia");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_EstBio_PorSustanciaInterno");

    //        entity.Property(e => e.AnalisisEstudiosComplementacion)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccExamenMedico>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_ExaMed_PorInterno");

    //        entity.ToTable("SVCC_ExamenMedico");

    //        entity.HasIndex(e => e.ActividadInterno, "SVCC_ExaMed_PorActividadInterno");

    //        entity.HasIndex(e => e.IdExamen, "SVCC_ExaMed_PorIdExamen");
    //    });

    //    modelBuilder.Entity<SvccMedidaPreventiva>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_MedPre_PorInterno");

    //        entity.ToTable("SVCC_MedidaPreventiva");

    //        entity.HasIndex(e => e.IdMedidaPreventiva, "SVCC_MedPre_PorIdMedidaPreventiva");

    //        entity.HasIndex(e => e.PuestoAfectadoInterno, "SVCC_MedPre_PorPuestoAfectadoInterno");
    //    });

    //    modelBuilder.Entity<SvccPresentacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Pre_PorInterno");

    //        entity.ToTable("SVCC_Presentacion");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_Pre_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.IdMotivo, "SVCC_Pre_PorIdMotivo");

    //        entity.HasIndex(e => e.PresentacionFecha, "SVCC_Pre_PorPresentacionFecha");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Observaciones).IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccPresentacion202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Pre_PorInterno_202503281516");

    //        entity.ToTable("SVCC_Presentacion_202503281516");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Observaciones).IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccProveedor>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Pro_PorInterno");

    //        entity.ToTable("SVCC_Proveedor");

    //        entity.HasIndex(e => e.Cuit, "SVCC_Pro_PorCuit");

    //        entity.HasIndex(e => e.NombreComercial, "SVCC_Pro_PorNombreComercial");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_Pro_PorSustanciaInterno");

    //        entity.Property(e => e.NombreComercial)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccPuesto>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Pue_PorInterno");

    //        entity.ToTable("SVCC_Puesto");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Pue_PorEstablecimientoDeclaradoInterno");

    //        entity.Property(e => e.Ciuo).HasColumnName("CIUO");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccPuesto202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Pue_PorInterno_202503281516");

    //        entity.ToTable("SVCC_Puesto_202503281516");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Pue_PorEstablecimientoDeclaradoInterno_202503281516");

    //        entity.Property(e => e.Ciuo).HasColumnName("CIUO");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccPuestoAfectado>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_PueAfe_PorInterno");

    //        entity.ToTable("SVCC_PuestoAfectado");

    //        entity.HasIndex(e => e.CapacitacionSobreRiesgos, "SVCC_PueAfe_PorCapacitacionSobreRiesgos");

    //        entity.HasIndex(e => e.DescripcionActividad, "SVCC_PueAfe_PorDescripcionActividad");

    //        entity.HasIndex(e => e.DescripcionEstudios, "SVCC_PueAfe_PorDescripcionEstudios");

    //        entity.HasIndex(e => e.EntregaElementosDeProteccion, "SVCC_PueAfe_PorEntregaElementosDeProteccion");

    //        entity.HasIndex(e => e.IdPuesto, "SVCC_PueAfe_PorIdPuesto");

    //        entity.HasIndex(e => e.InformaSobreRiesgos, "SVCC_PueAfe_PorInformaSobreRiesgos");

    //        entity.HasIndex(e => e.LicenciaEspecial, "SVCC_PueAfe_PorLicenciaEspecial");

    //        entity.HasIndex(e => e.PuestoInterno, "SVCC_PueAfe_PorPuestoInterno");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_PueAfe_PorSustanciaInterno");

    //        entity.Property(e => e.DescripcionActividad)
    //            .HasMaxLength(300)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DescripcionEstudios)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccPuestoAfectado202504070946>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_PueAfe_PorInterno_202504070946");

    //        entity.ToTable("SVCC_PuestoAfectado_202504070946");

    //        entity.HasIndex(e => e.CapacitacionSobreRiesgos, "SVCC_PueAfe_PorCapacitacionSobreRiesgos_202504070946");

    //        entity.HasIndex(e => e.DescripcionActividad, "SVCC_PueAfe_PorDescripcionActividad_202504070946");

    //        entity.HasIndex(e => e.DescripcionEstudios, "SVCC_PueAfe_PorDescripcionEstudios_202504070946");

    //        entity.HasIndex(e => e.EntregaElementosDeProteccion, "SVCC_PueAfe_PorEntregaElementosDeProteccion_202504070946");

    //        entity.HasIndex(e => e.IdPuesto, "SVCC_PueAfe_PorIdPuesto_202504070946");

    //        entity.HasIndex(e => e.InformaSobreRiesgos, "SVCC_PueAfe_PorInformaSobreRiesgos_202504070946");

    //        entity.HasIndex(e => e.LicenciaEspecial, "SVCC_PueAfe_PorLicenciaEspecial_202504070946");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_PueAfe_PorSustanciaInterno_202504070946");

    //        entity.Property(e => e.DescripcionActividad)
    //            .HasMaxLength(300)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DescripcionEstudios)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccResponsable>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Res_PorInterno");

    //        entity.ToTable("SVCC_Responsable");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Res_PorEstablecimientoDeclaradoInterno");

    //        entity.Property(e => e.Matricula)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccResponsable202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Res_PorInterno_202503281516");

    //        entity.ToTable("SVCC_Responsable_202503281516");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Res_PorEstablecimientoDeclaradoInterno_202503281516");

    //        entity.Property(e => e.Matricula)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccResponsableInstalacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_ResIns_PorInterno");

    //        entity.ToTable("SVCC_ResponsableInstalacion");

    //        entity.HasIndex(e => e.Cuil, "SVCC_ResIns_PorCuil");

    //        entity.HasIndex(e => e.DomicilioHabilitacion, "SVCC_ResIns_PorDomicilioHabilitacion");

    //        entity.HasIndex(e => e.EquipoRadiologicoInterno, "SVCC_ResIns_PorEquipoRadiologicoInterno");

    //        entity.HasIndex(e => e.NroLicenciaHabilitante, "SVCC_ResIns_PorNroLicenciaHabilitante");

    //        entity.Property(e => e.DomicilioHabilitacion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaExpedicion).HasColumnType("datetime");
    //        entity.Property(e => e.FechaVencimiento).HasColumnType("datetime");
    //        entity.Property(e => e.NroLicenciaHabilitante)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccResponsableUso>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_ResUso_PorInterno");

    //        entity.ToTable("SVCC_ResponsableUso");

    //        entity.HasIndex(e => e.AutorizacionIndividual, "SVCC_ResUso_PorAutorizacionIndividual");

    //        entity.HasIndex(e => e.Cuil, "SVCC_ResUso_PorCuil");

    //        entity.HasIndex(e => e.EquipoRadiologicoInterno, "SVCC_ResUso_PorEquipoRadiologicoInterno");

    //        entity.HasIndex(e => e.MatriculaProfesional, "SVCC_ResUso_PorMatriculaProfesional");

    //        entity.HasIndex(e => e.NroPermisoHabilitante, "SVCC_ResUso_PorNroPermisoHabilitante");

    //        entity.Property(e => e.AutorizacionIndividual)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaExpedicion).HasColumnType("datetime");
    //        entity.Property(e => e.FechaVencimiento).HasColumnType("datetime");
    //        entity.Property(e => e.MatriculaProfesional)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NroPermisoHabilitante)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccSector>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Sec_PorInterno");

    //        entity.ToTable("SVCC_Sector");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Sec_PorEstablecimientoDeclaradoInterno");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccSector202503281516>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Sec_PorInterno_202503281516");

    //        entity.ToTable("SVCC_Sector_202503281516");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Sec_PorEstablecimientoDeclaradoInterno_202503281516");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccSustancium>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Sus_PorInterno");

    //        entity.ToTable("SVCC_Sustancia");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_Sus_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.IdEstablecimientoEmpresa, "SVCC_Sus_PorIdEstablecimientoEmpresa");

    //        entity.HasIndex(e => e.IdSustancia, "SVCC_Sus_PorIdSustancia");

    //        entity.HasIndex(e => e.NombreComercial, "SVCC_Sus_PorNombreComercial");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_Sus_PorPresentacionInterno");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.NombreComercial)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<SvccTrabajador>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Tra_PorInterno");

    //        entity.ToTable("SVCC_Trabajador");

    //        entity.HasIndex(e => e.Cuil, "SVCC_Tra_PorCuil");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_Tra_PorEmpleadorCUIT");

    //        entity.HasIndex(e => e.EstablecimientoDeclaradoInterno, "SVCC_Tra_PorEstablecimientoDeclaradoInterno");

    //        entity.HasIndex(e => e.IdEstablecimientoEmpresa, "SVCC_Tra_PorIdEstablecimientoEmpresa");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_Tra_PorPresentacionInterno");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //    });

    //    modelBuilder.Entity<SvccTrabajador202504070946>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Tra_PorInterno_202504070946");

    //        entity.ToTable("SVCC_Trabajador_202504070946");

    //        entity.HasIndex(e => e.Cuil, "SVCC_Tra_PorCuil_202504070946");

    //        entity.HasIndex(e => e.EmpleadorCuit, "SVCC_Tra_PorEmpleadorCUIT_202504070946");

    //        entity.HasIndex(e => e.IdEstablecimientoEmpresa, "SVCC_Tra_PorIdEstablecimientoEmpresa_202504070946");

    //        entity.HasIndex(e => e.PresentacionInterno, "SVCC_Tra_PorPresentacionInterno_202504070946");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //    });

    //    modelBuilder.Entity<SvccUtilizacion>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("SVCC_Uti_PorInterno");

    //        entity.ToTable("SVCC_Utilizacion");

    //        entity.HasIndex(e => e.ModoDeEmpleo, "SVCC_Uti_PorModoDeEmpleo");

    //        entity.HasIndex(e => e.SustanciaInterno, "SVCC_Uti_PorSustanciaInterno");

    //        entity.HasIndex(e => e.UsoOrigen, "SVCC_Uti_PorUsoOrigen");
    //    });

    //    modelBuilder.Entity<TasasUniforme>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("TasUni_x_Interno");

    //        entity.ToTable("TasasUniforme");

    //        entity.HasIndex(e => e.CoberturaPeriodoDesde, "TasUni_x_CoberturaPeriodoDesde");

    //        entity.Property(e => e.Porcentaje).HasColumnType("decimal(5, 2)");
    //    });

    //    modelBuilder.Entity<Usuario>(entity =>
    //    {
    //        entity.HasKey(e => e.UsuariosId);

    //        entity.Property(e => e.Email)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Password)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Usuario1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("Usuario");
    //    });

    //    modelBuilder.Entity<UsuariosWeb>(entity =>
    //    {
    //        entity.ToTable("UsuariosWeb");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EMail)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("eMail");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(80)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Password)
    //            .HasMaxLength(12)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Usuario)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VAfipTransferencia>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vAfipTransferencias");

    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IndDbCr)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VAvisoObra>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vAvisoObra");

    //        entity.Property(e => e.ActAlbanileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAltaMediaTension)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAscensores)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActDemolicion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActElectricidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActEstructMetalicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActExcavacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActHa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ActHA");
    //        entity.Property(e => e.ActInstalaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMayorMilSupCubierta)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMediosIzaje)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMontajesElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActOtros)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ActPintura)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActSilletas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifComerciales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifOficinas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifPisosMultiples)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEscuelas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqHospitales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqUrbanizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqViviendas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DireccionCalleRuta)
    //            .HasMaxLength(75)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("DireccionCPA");
    //        entity.Property(e => e.DireccionDeptoPartido)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionLocalidad)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionNumero)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DuctosEstaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosTuberias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngCivAeropuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAlcantarillas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAutopistas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCalles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCaminos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrFerroviarias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrHidraulicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuentes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivTuneles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.MonIndDestileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndGenElectrica)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndManufUrbana)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndMineria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo1)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("_ObraTipo");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OperacionTipo1)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("_OperacionTipo");
    //        entity.Property(e => e.OtrasConstExcavaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstAireAcon)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstHidrGas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstReparaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesComunicaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesTransElectAv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectAV");
    //        entity.Property(e => e.RedesTransElectBv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectBV");
    //    });

    //    modelBuilder.Entity<VAvisoObraUltimo>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vAvisoObraUltimo");

    //        entity.Property(e => e.ActAlbanileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAltaMediaTension)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAscensores)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActDemolicion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActElectricidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActEstructMetalicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActExcavacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActHa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ActHA");
    //        entity.Property(e => e.ActInstalaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMayorMilSupCubierta)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMediosIzaje)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMontajesElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActOtros)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ActPintura)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActSilletas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifComerciales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifOficinas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifPisosMultiples)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEscuelas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqHospitales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqUrbanizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqViviendas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DireccionCalleRuta)
    //            .HasMaxLength(75)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("DireccionCPA");
    //        entity.Property(e => e.DireccionDeptoPartido)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionLocalidad)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionNumero)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DuctosEstaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosTuberias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngCivAeropuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAlcantarillas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAutopistas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCalles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCaminos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrFerroviarias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrHidraulicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuentes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivTuneles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndDestileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndGenElectrica)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndManufUrbana)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndMineria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo1)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("_ObraTipo");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OperacionTipo1)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("_OperacionTipo");
    //        entity.Property(e => e.OtrasConstExcavaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstAireAcon)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstHidrGas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstReparaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesComunicaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesTransElectAv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectAV");
    //        entity.Property(e => e.RedesTransElectBv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectBV");
    //    });

    //    modelBuilder.Entity<VAvisoObraUltimoConfirmado>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vAvisoObraUltimoConfirmado");

    //        entity.Property(e => e.ActAlbanileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAltaMediaTension)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActAscensores)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActDemolicion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActElectricidad)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActEstructMetalicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActExcavacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActHa)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ActHA");
    //        entity.Property(e => e.ActInstalaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMayorMilSupCubierta)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMediosIzaje)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActMontajesElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActOtros)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ActPintura)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ActSilletas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifComerciales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifOficinas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEdifPisosMultiples)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqEscuelas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqHospitales)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqUrbanizacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ArqViviendas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DireccionCalleRuta)
    //            .HasMaxLength(75)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionCpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("DireccionCPA");
    //        entity.Property(e => e.DireccionDeptoPartido)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionLocalidad)
    //            .HasMaxLength(40)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DireccionNumero)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DuctosEstaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DuctosTuberias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngCivAeropuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAlcantarillas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivAutopistas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCalles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivCaminos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrFerroviarias)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivObrHidraulicas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuentes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivPuertos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngCivTuneles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndDestileria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndGenElectrica)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndManufUrbana)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndMineria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.MonIndOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ObraTipo1)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("_ObraTipo");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.OperacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OperacionTipo1)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("_OperacionTipo");
    //        entity.Property(e => e.OtrasConstExcavaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstAireAcon)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstElectro)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstInstHidrGas)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.OtrasConstReparaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesComunicaciones)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesOtros)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RedesTransElectAv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectAV");
    //        entity.Property(e => e.RedesTransElectBv)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("RedesTransElectBV");
    //    });

    //    modelBuilder.Entity<VCapitadora>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vCapitadora");

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EsCapitadora)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VCapitadoraZona>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vCapitadoraZona");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //    });

    //    modelBuilder.Entity<VCcmmcaso>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vCCMMCasos");

    //        entity.Property(e => e.AfiSrtlProvinciaId).HasColumnName("Afi_SRTL_ProvinciaId");
    //        entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
    //        entity.Property(e => e.DenAfiNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("Den_AfiNombre");
    //        entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
    //        entity.Property(e => e.DenEmpOcCodLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Den_EmpOcCodLocalidad");
    //        entity.Property(e => e.DenEmpRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("Den_EmpRazonSocial");
    //        entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
    //        entity.Property(e => e.DenSiniestroTipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength()
    //            .HasColumnName("Den_SiniestroTipo");
    //        entity.Property(e => e.EmpOcSrtlProvinciaId).HasColumnName("EmpOc_SRTL_ProvinciaId");
    //        entity.Property(e => e.EmpSrtlProvinciaId).HasColumnName("Emp_SRTL_ProvinciaId");
    //        entity.Property(e => e.EstSrtlProvinciaId).HasColumnName("Est_SRTL_ProvinciaId");
    //        entity.Property(e => e.EstadoDescripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("_EstadoDescripcion");
    //        entity.Property(e => e.Expediente)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.HonLetrApellidoNombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.HonLetrCuil).HasColumnName("HonLetrCUIL");
    //        entity.Property(e => e.HonLetrDomicilioElectronico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.HonLetrTelefono)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.RefCcmmmotDescripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("RefCCMMMot_Descripcion");
    //        entity.Property(e => e.RefCcmmtipDescripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("RefCCMMTip_Descripcion");
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<VComercializador>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vComercializador");

    //        entity.Property(e => e.AplicaIva).HasColumnName("AplicaIVA");
    //        entity.Property(e => e.CanalInterviniente)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(63)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Matricula)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Movil)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ReferenteActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_ActividadPrincipal");
    //        entity.Property(e => e.ReferenteCodLocalidadPostal).HasColumnName("Referente_CodLocalidadPostal");
    //        entity.Property(e => e.ReferenteCodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_CodLocalidadSRT");
    //        entity.Property(e => e.ReferenteDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioCalle");
    //        entity.Property(e => e.ReferenteDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioDpto");
    //        entity.Property(e => e.ReferenteDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioEntreCalle1");
    //        entity.Property(e => e.ReferenteDomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioEntreCalle2");
    //        entity.Property(e => e.ReferenteDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioNro");
    //        entity.Property(e => e.ReferenteDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioPiso");
    //        entity.Property(e => e.ReferenteEmail)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_email");
    //        entity.Property(e => e.ReferenteEstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_EstadoClave");
    //        entity.Property(e => e.ReferenteFechaNacimiento).HasColumnName("Referente_FechaNacimiento");
    //        entity.Property(e => e.ReferenteIdActividadPrincipal).HasColumnName("Referente_IdActividadPrincipal");
    //        entity.Property(e => e.ReferenteIdPersona).HasColumnName("Referente_IdPersona");
    //        entity.Property(e => e.ReferenteNroDocumento).HasColumnName("Referente_NroDocumento");
    //        entity.Property(e => e.ReferenteRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_RazonSocial");
    //        entity.Property(e => e.ReferenteSrtlocalidadInterno).HasColumnName("Referente_SRTLocalidadInterno");
    //        entity.Property(e => e.ReferenteTelefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_Telefonos");
    //        entity.Property(e => e.ReferenteTipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_TipoClave");
    //        entity.Property(e => e.ReferenteTipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_TipoDocumento");
    //        entity.Property(e => e.ReferenteTipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_TipoPersona");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VComercializadorCuentaCorriente>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vComercializadorCuentaCorriente");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Iva).HasColumnName("IVA");
    //        entity.Property(e => e.Origen)
    //            .HasMaxLength(13)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
    //        entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
    //    });

    //    modelBuilder.Entity<VComercializadorCuentaCorrienteResuman>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vComercializadorCuentaCorrienteResumen");

    //        entity.Property(e => e.Iva).HasColumnName("IVA");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
    //        entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
    //    });

    //    modelBuilder.Entity<VComercializadorPeriodosPago>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vComercializadorPeriodosPagos");

    //        entity.Property(e => e.Iva).HasColumnName("IVA");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
    //        entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
    //    });

    //    modelBuilder.Entity<VDdjjafiliado>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vDDJJAfiliado");
    //    });

    //    modelBuilder.Entity<VDdjjempresa>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vDDJJEmpresa");
    //    });

    //    modelBuilder.Entity<VDemandasJudiciale>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vDemandasJudiciales");

    //        entity.Property(e => e.AccidentePrevio)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AltaProfMediacionPrevia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CasoDudoso)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CoberturaPmi)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("CoberturaPMI");
    //        entity.Property(e => e.DemJudActJudExpedienteNro)
    //            .HasMaxLength(18)
    //            .IsUnicode(false)
    //            .HasColumnName("DemJudActJud_ExpedienteNro");
    //        entity.Property(e => e.DemJudActJudInterno).HasColumnName("DemJudActJud_Interno");
    //        entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
    //        entity.Property(e => e.DenAfiNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("Den_AfiNombre");
    //        entity.Property(e => e.DenDenunciaNro).HasColumnName("Den_DenunciaNro");
    //        entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
    //        entity.Property(e => e.DenEmpRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("Den_EmpRazonSocial");
    //        entity.Property(e => e.DenInterno).HasColumnName("Den_Interno");
    //        entity.Property(e => e.DenSinAltaMedicaFecha).HasColumnName("DenSin_AltaMedicaFecha");
    //        entity.Property(e => e.DenSinInterno).HasColumnName("DenSin_Interno");
    //        entity.Property(e => e.DenSinSiniestroFecha).HasColumnName("DenSin_SiniestroFecha");
    //        entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
    //        entity.Property(e => e.DenSiniestroTipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength()
    //            .HasColumnName("Den_SiniestroTipo");
    //        entity.Property(e => e.DocumentacionTipo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.MediacionConciliada)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.NotiSrtanexoArchivos)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTAnexoArchivos");
    //        entity.Property(e => e.NotiSrtanexoArchivosFecha).HasColumnName("NotiSRTAnexoArchivosFecha");
    //        entity.Property(e => e.NotiSrtanexoArchivosPlazo).HasColumnName("NotiSRTAnexoArchivosPlazo");
    //        entity.Property(e => e.NotiSrtcambiaLetradoPerito)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCambiaLetradoPerito");
    //        entity.Property(e => e.NotiSrtcambiaLetradoPeritoFecha).HasColumnName("NotiSRTCambiaLetradoPeritoFecha");
    //        entity.Property(e => e.NotiSrtcambiaLetradoPeritoPlazo).HasColumnName("NotiSRTCambiaLetradoPeritoPlazo");
    //        entity.Property(e => e.NotiSrtcargaDatosSistema)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCargaDatosSistema");
    //        entity.Property(e => e.NotiSrtcargaDatosSistemaFecha).HasColumnName("NotiSRTCargaDatosSistemaFecha");
    //        entity.Property(e => e.NotiSrtcargaDatosSistemaPlazo).HasColumnName("NotiSRTCargaDatosSistemaPlazo");
    //        entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientes)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCargaProfesionalesIntervinientes");
    //        entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesFecha).HasColumnName("NotiSRTCargaProfesionalesIntervinientesFecha");
    //        entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesPlazo).HasColumnName("NotiSRTCargaProfesionalesIntervinientesPlazo");
    //        entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferibles)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTCargarDatosObligatoriosDiferibles");
    //        entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesFecha).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesFecha");
    //        entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesPlazo).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesPlazo");
    //        entity.Property(e => e.NotiSrtinformarActuacionJudicial)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTInformarActuacionJudicial");
    //        entity.Property(e => e.NotiSrtinformarDictamen)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("NotiSRTInformarDictamen");
    //        entity.Property(e => e.NotiSrtinformarDictamenFecha).HasColumnName("NotiSRTInformarDictamenFecha");
    //        entity.Property(e => e.NotiSrtinformarDictamenPlazo).HasColumnName("NotiSRTInformarDictamenPlazo");
    //        entity.Property(e => e.Prioridad).HasColumnName("_Prioridad");
    //        entity.Property(e => e.ProximoPlazo).HasColumnName("_ProximoPlazo");
    //        entity.Property(e => e.RubricadoAsentarDatosSegunRaj).HasColumnName("RubricadoAsentarDatosSegunRAJ");
    //        entity.Property(e => e.RubricadoAsentarMediacionRaj).HasColumnName("RubricadoAsentarMediacionRAJ");
    //        entity.Property(e => e.SiniSinAltaRegistroMediacionRaj).HasColumnName("SiniSinAltaRegistroMediacionRAJ");
    //        entity.Property(e => e.SiniestroAlta)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.SiniestroRechazado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<VDenunciaInvestigacionesAt>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vDenunciaInvestigacionesAT");

    //        entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
    //        entity.Property(e => e.DenAfiNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("Den_AfiNombre");
    //        entity.Property(e => e.DenDenunciaNro).HasColumnName("Den_DenunciaNro");
    //        entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
    //        entity.Property(e => e.DenEmpRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength()
    //            .HasColumnName("Den_EmpRazonSocial");
    //        entity.Property(e => e.DenInterno).HasColumnName("Den_Interno");
    //        entity.Property(e => e.DenSinInterno).HasColumnName("DenSin_Interno");
    //        entity.Property(e => e.DenSinRoamanio).HasColumnName("DenSin_ROAMAnio");
    //        entity.Property(e => e.DenSinRoaminterno).HasColumnName("DenSin_ROAMInterno");
    //        entity.Property(e => e.DenSinRoamnumero).HasColumnName("DenSin_ROAMNumero");
    //        entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
    //        entity.Property(e => e.DenSiniestroTipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength()
    //            .HasColumnName("Den_SiniestroTipo");
    //        entity.Property(e => e.InvAtEstado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .HasColumnName("InvAT_Estado");
    //        entity.Property(e => e.InvAtEstadoDescripcion)
    //            .HasMaxLength(11)
    //            .IsUnicode(false)
    //            .HasColumnName("_InvAT_EstadoDescripcion");
    //        entity.Property(e => e.InvAtInterno).HasColumnName("InvAT_Interno");
    //        entity.Property(e => e.InvAtRealizada).HasColumnName("InvAT_Realizada");
    //        entity.Property(e => e.InvAtTipo).HasColumnName("InvAT_Tipo");
    //        entity.Property(e => e.Prioridad).HasColumnName("_Prioridad");
    //        entity.Property(e => e.RefRoamRoamdetalle)
    //            .HasMaxLength(500)
    //            .IsFixedLength()
    //            .HasColumnName("RefROAM_ROAMDetalle");
    //        entity.Property(e => e.RoamnumeroAnio)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ROAMNumeroAnio");
    //    });

    //    modelBuilder.Entity<VEmpleador>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleador");

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Ciiusec1).HasColumnName("CIIUSec1");
    //        entity.Property(e => e.Ciiusec2).HasColumnName("CIIUSec2");
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.GrupoCiiu).HasColumnName("GrupoCIIU");
    //        entity.Property(e => e.Nombre1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.Nombre2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.NotificacionRgrl)
    //            .HasColumnType("datetime")
    //            .HasColumnName("NotificacionRGRL");
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefEmpInterno).HasColumnName("RefEmp_Interno");
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
    //        entity.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");
    //    });

    //    modelBuilder.Entity<VEmpleadorDdjj>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorDDJJ");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Ffep).HasColumnName("FFEP");
    //        entity.Property(e => e.OrigenDdjj)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("OrigenDDJJ");
    //        entity.Property(e => e.Presentacion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
    //        entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
    //        entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
    //    });

    //    modelBuilder.Entity<VEmpleadorDdjj202409231744>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorDDJJ_202409231744");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Ffep).HasColumnName("FFEP");
    //        entity.Property(e => e.OrigenDdjj)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("OrigenDDJJ");
    //        entity.Property(e => e.Presentacion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
    //        entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
    //        entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
    //    });

    //    modelBuilder.Entity<VEmpleadorDdjj20241210>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorDDJJ_20241210");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Ffep).HasColumnName("FFEP");
    //        entity.Property(e => e.OrigenDdjj)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("OrigenDDJJ");
    //        entity.Property(e => e.Presentacion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
    //        entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
    //        entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
    //    });

    //    modelBuilder.Entity<VEmpleadorDdjj240715>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorDDJJ_240715");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Ffep).HasColumnName("FFEP");
    //        entity.Property(e => e.OrigenDdjj)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("OrigenDDJJ");
    //        entity.Property(e => e.Presentacion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
    //        entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
    //        entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
    //    });

    //    modelBuilder.Entity<VEmpleadorDdjj250204>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorDDJJ_250204");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Ffep).HasColumnName("FFEP");
    //        entity.Property(e => e.OrigenDdjj)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("OrigenDDJJ");
    //        entity.Property(e => e.Presentacion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
    //        entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
    //        entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
    //    });

    //    modelBuilder.Entity<VEmpleadorDdjj250205>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorDDJJ_250205");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Ffep).HasColumnName("FFEP");
    //        entity.Property(e => e.OrigenDdjj)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("OrigenDDJJ");
    //        entity.Property(e => e.Presentacion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
    //        entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
    //        entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
    //    });

    //    modelBuilder.Entity<VEmpleadorPagosComercializador>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vEmpleadorPagosComercializador");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Iva).HasColumnName("IVA");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
    //        entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
    //    });

    //    modelBuilder.Entity<VExamenesPeriodico>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vExamenesPeriodicos");

    //        entity.Property(e => e.ConfirmacionRar)
    //            .HasColumnType("datetime")
    //            .HasColumnName("ConfirmacionRAR");
    //        entity.Property(e => e.Creacion).HasColumnType("datetime");
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoDescripcion)
    //            .HasMaxLength(18)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FormulariosRarinterno).HasColumnName("FormulariosRARInterno");
    //        entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
    //        entity.Property(e => e.PrestadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Prioridad).HasColumnType("numeric(12, 0)");
    //    });

    //    modelBuilder.Entity<VExamenesPeriodicosTrabajadore>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vExamenesPeriodicosTrabajadores");

    //        entity.Property(e => e.Accion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.AccionDescripcion)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .HasColumnName("Accion_Descripcion");
    //        entity.Property(e => e.AutDocDocumento).HasColumnName("AutDoc_Documento");
    //        entity.Property(e => e.AutDocNombre)
    //            .HasMaxLength(30)
    //            .IsUnicode(false)
    //            .HasColumnName("AutDoc_Nombre");
    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Finalizacion).HasColumnType("datetime");
    //        entity.Property(e => e.Ingreso).HasColumnType("datetime");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(1023)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Sector)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtsacDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSAC_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VExamenesPeriodicosTrabajadoresExamene>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vExamenesPeriodicosTrabajadoresExamenes");

    //        entity.Property(e => e.AutDocDocumento).HasColumnName("AutDoc_Documento");
    //        entity.Property(e => e.AutDocNombre)
    //            .HasMaxLength(30)
    //            .IsUnicode(false)
    //            .HasColumnName("AutDoc_Nombre");
    //        entity.Property(e => e.ExaPerTraAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ExaPerTra_Accion");
    //        entity.Property(e => e.ExaPerTraAccionDescripcion)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .HasColumnName("ExaPerTra_Accion_Descripcion");
    //        entity.Property(e => e.ExaPerTraAgenteCodigo).HasColumnName("ExaPerTra_AgenteCodigo");
    //        entity.Property(e => e.ExaPerTraCuil).HasColumnName("ExaPerTra_CUIL");
    //        entity.Property(e => e.ExaPerTraExamenesPeriodicosInterno).HasColumnName("ExaPerTra_ExamenesPeriodicosInterno");
    //        entity.Property(e => e.ExaPerTraExposicionHoras).HasColumnName("ExaPerTra_ExposicionHoras");
    //        entity.Property(e => e.ExaPerTraFinalizacion)
    //            .HasColumnType("datetime")
    //            .HasColumnName("ExaPerTra_Finalizacion");
    //        entity.Property(e => e.ExaPerTraIngreso)
    //            .HasColumnType("datetime")
    //            .HasColumnName("ExaPerTra_Ingreso");
    //        entity.Property(e => e.ExaPerTraInterno).HasColumnName("ExaPerTra_Interno");
    //        entity.Property(e => e.ExaPerTraNombre)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("ExaPerTra_Nombre");
    //        entity.Property(e => e.ExaPerTraObservaciones)
    //            .HasMaxLength(1023)
    //            .IsUnicode(false)
    //            .HasColumnName("ExaPerTra_Observaciones");
    //        entity.Property(e => e.ExaPerTraOperador).HasColumnName("ExaPerTra_Operador");
    //        entity.Property(e => e.ExaPerTraSector)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("ExaPerTra_Sector");
    //        entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.NumeroUnico).HasColumnName("_NumeroUnico");
    //        entity.Property(e => e.Realizacion).HasColumnType("datetime");
    //        entity.Property(e => e.RefExaPerTipDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("RefExaPerTip_Descripcion");
    //        entity.Property(e => e.Resultado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.ResultadoDescripcion)
    //            .HasMaxLength(52)
    //            .IsUnicode(false)
    //            .HasColumnName("Resultado_Descripcion");
    //        entity.Property(e => e.SrtsacDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSAC_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VFirmante>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vFirmante");

    //        entity.Property(e => e.Cuil).HasColumnName("CUIL");
    //        entity.Property(e => e.Denominacion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ReferenteActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_ActividadPrincipal");
    //        entity.Property(e => e.ReferenteCodLocalidadPostal).HasColumnName("Referente_CodLocalidadPostal");
    //        entity.Property(e => e.ReferenteCodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_CodLocalidadSRT");
    //        entity.Property(e => e.ReferenteDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioCalle");
    //        entity.Property(e => e.ReferenteDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioDpto");
    //        entity.Property(e => e.ReferenteDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioEntreCalle1");
    //        entity.Property(e => e.ReferenteDomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioEntreCalle2");
    //        entity.Property(e => e.ReferenteDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioNro");
    //        entity.Property(e => e.ReferenteDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Referente_DomicilioPiso");
    //        entity.Property(e => e.ReferenteEmail)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_email");
    //        entity.Property(e => e.ReferenteEstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_EstadoClave");
    //        entity.Property(e => e.ReferenteFechaNacimiento).HasColumnName("Referente_FechaNacimiento");
    //        entity.Property(e => e.ReferenteIdActividadPrincipal).HasColumnName("Referente_IdActividadPrincipal");
    //        entity.Property(e => e.ReferenteIdPersona).HasColumnName("Referente_IdPersona");
    //        entity.Property(e => e.ReferenteNroDocumento).HasColumnName("Referente_NroDocumento");
    //        entity.Property(e => e.ReferenteRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_RazonSocial");
    //        entity.Property(e => e.ReferenteSrtlocalidadInterno).HasColumnName("Referente_SRTLocalidadInterno");
    //        entity.Property(e => e.ReferenteTelefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_Telefonos");
    //        entity.Property(e => e.ReferenteTipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_TipoClave");
    //        entity.Property(e => e.ReferenteTipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_TipoDocumento");
    //        entity.Property(e => e.ReferenteTipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Referente_TipoPersona");
    //        entity.Property(e => e.SrtfirmantePolizaInterno).HasColumnName("SRTFirmantePolizaInterno");
    //    });

    //    modelBuilder.Entity<VFormulariosRar>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vFormulariosRAR");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
    //        entity.Property(e => e.FechaPresentacion).HasColumnType("datetime");
    //    });

    //    modelBuilder.Entity<VPesecaratula>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vPESECaratula");

    //        entity.Property(e => e.AlertaIgeempleador).HasColumnName("AlertaIGEEmpleador");
    //        entity.Property(e => e.AlertaIgesrt).HasColumnName("AlertaIGESRT");
    //        entity.Property(e => e.AlertaNotificacionSrt).HasColumnName("AlertaNotificacionSRT");
    //        entity.Property(e => e.AlertaPrs).HasColumnName("AlertaPRS");
    //        entity.Property(e => e.AlertaPrssrt).HasColumnName("AlertaPRSSRT");
    //        entity.Property(e => e.EmpleadorCorreo)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.EmpleadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorTelefono)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ExclusionObservaciones)
    //            .HasMaxLength(3000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.NotificacionMuestraSrt).HasColumnName("NotificacionMuestraSRT");
    //    });

    //    modelBuilder.Entity<VPoliza>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vPoliza");

    //        entity.Property(e => e.AlicuotaCuotaVariable).HasColumnName("Alicuota_CuotaVariable");
    //        entity.Property(e => e.AlicuotaFfe).HasColumnName("Alicuota_FFE");
    //        entity.Property(e => e.AlicuotaNivel).HasColumnName("Alicuota_Nivel");
    //        entity.Property(e => e.AlicuotaPagoIlt).HasColumnName("Alicuota_PagoILT");
    //        entity.Property(e => e.AlicuotaSumaFija).HasColumnName("Alicuota_SumaFija");
    //        entity.Property(e => e.ArchivoBase64).IsUnicode(false);
    //        entity.Property(e => e.Bonificacion)
    //            .HasMaxLength(31)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.ClausulaPenal)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ComercializadorCuil).HasColumnName("Comercializador_CUIL");
    //        entity.Property(e => e.ComercializadorEmail)
    //            .HasMaxLength(63)
    //            .IsUnicode(false)
    //            .HasColumnName("Comercializador_Email");
    //        entity.Property(e => e.ComercializadorMatricula)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Comercializador_Matricula");
    //        entity.Property(e => e.ComercializadorMovil)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Comercializador_Movil");
    //        entity.Property(e => e.ComercializadorReferenteRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Comercializador_Referente_RazonSocial");
    //        entity.Property(e => e.ComercializadorTelefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Comercializador_Telefono");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.EmpleadorDenominacion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Denominacion");
    //        entity.Property(e => e.EmpleadorDomicilioAltura)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Altura");
    //        entity.Property(e => e.EmpleadorDomicilioCalle)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Calle");
    //        entity.Property(e => e.EmpleadorDomicilioCp).HasColumnName("Empleador_Domicilio_CP");
    //        entity.Property(e => e.EmpleadorDomicilioDepto)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Depto");
    //        entity.Property(e => e.EmpleadorDomicilioLocalidadCodigo).HasColumnName("Empleador_Domicilio_Localidad_Codigo");
    //        entity.Property(e => e.EmpleadorDomicilioLocalidadDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Localidad_Descripcion");
    //        entity.Property(e => e.EmpleadorDomicilioPiso)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Piso");
    //        entity.Property(e => e.EmpleadorDomicilioProvinciaCodigo).HasColumnName("Empleador_Domicilio_Provincia_Codigo");
    //        entity.Property(e => e.EmpleadorDomicilioProvinciaDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Domicilio_Provincia_Descripcion");
    //        entity.Property(e => e.EmpleadorEmail)
    //            .HasMaxLength(63)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Email");
    //        entity.Property(e => e.EmpleadorMovil)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Movil");
    //        entity.Property(e => e.EmpleadorTelefono)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("Empleador_Telefono");
    //        entity.Property(e => e.EstadoCodigo).HasColumnName("Estado_Codigo");
    //        entity.Property(e => e.EstadoFecha)
    //            .HasColumnType("datetime")
    //            .HasColumnName("Estado_Fecha");
    //        entity.Property(e => e.FirmanteArtCuil).HasColumnName("FirmanteART_CUIL");
    //        entity.Property(e => e.FirmanteArtDenominacion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("FirmanteART_Denominacion");
    //        entity.Property(e => e.FirmanteArtinterno).HasColumnName("FirmanteARTInterno");
    //        entity.Property(e => e.FirmanteEmpleadorCuil).HasColumnName("FirmanteEmpleador_CUIL");
    //        entity.Property(e => e.FirmanteEmpleadorDenominacion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("FirmanteEmpleador_Denominacion");
    //        entity.Property(e => e.MovimientoCodigoOperacion).HasColumnName("Movimiento_CodigoOperacion");
    //        entity.Property(e => e.MovimientoFecha)
    //            .HasColumnType("datetime")
    //            .HasColumnName("Movimiento_Fecha");
    //        entity.Property(e => e.MovimientoPdmId).HasColumnName("Movimiento_PdmId");
    //        entity.Property(e => e.ReferenciaArt)
    //            .HasMaxLength(31)
    //            .IsUnicode(false)
    //            .HasColumnName("ReferenciaART");
    //        entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
    //        entity.Property(e => e.SrtpolizaInterno).HasColumnName("SRTPolizaInterno");
    //        entity.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
    //        entity.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");
    //    });

    //    modelBuilder.Entity<VPrestador>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vPrestador");

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CertificadoSss).HasColumnName("CertificadoSSS");
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RCuit).HasColumnName("rCuit");
    //        entity.Property(e => e.RInterno).HasColumnName("rInterno");
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Referente)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VPreventor>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vPreventor");

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EsCapitadora)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VProvCtaCteProveedor>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vProvCtaCteProveedor");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Letra)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(24)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VProvEntidadFinanciera>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vProvEntidadFinanciera");

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VProveedor>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vProveedor");

    //        entity.Property(e => e.ActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cbu)
    //            .HasMaxLength(22)
    //            .IsUnicode(false)
    //            .HasColumnName("CBU");
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("email");
    //        entity.Property(e => e.EstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefProvSituacionIva).HasColumnName("RefProvSituacionIVA");
    //        entity.Property(e => e.Telefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VRefEmpleadorRegimene>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vRefEmpleadorRegimenes");

    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.TipoRegimen)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoRegimen1)
    //            .HasMaxLength(21)
    //            .IsUnicode(false)
    //            .HasColumnName("_TipoRegimen");
    //    });

    //    modelBuilder.Entity<VRefEstablecimiento>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vRefEstablecimiento");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Ciiu2).HasColumnName("CIIU2");
    //        entity.Property(e => e.CodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("CodLocalidadSRT");
    //        entity.Property(e => e.Cp).HasColumnName("CP");
    //        entity.Property(e => e.Cpa)
    //            .HasMaxLength(8)
    //            .IsUnicode(false)
    //            .HasColumnName("CPA");
    //        entity.Property(e => e.Cuit).HasColumnName("CUIT");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioNro)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstadoAccion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstadoSituacion)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefActividadPrincipal)
    //            .HasMaxLength(200)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_ActividadPrincipal");
    //        entity.Property(e => e.RefCodLocalidadPostal).HasColumnName("Ref_CodLocalidadPostal");
    //        entity.Property(e => e.RefCodLocalidadSrt)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_CodLocalidadSRT");
    //        entity.Property(e => e.RefDomicilioCalle)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_DomicilioCalle");
    //        entity.Property(e => e.RefDomicilioDpto)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_DomicilioDpto");
    //        entity.Property(e => e.RefDomicilioEntreCalle1)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_DomicilioEntreCalle1");
    //        entity.Property(e => e.RefDomicilioEntreCalle2)
    //            .HasMaxLength(50)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_DomicilioEntreCalle2");
    //        entity.Property(e => e.RefDomicilioNro)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_DomicilioNro");
    //        entity.Property(e => e.RefDomicilioPiso)
    //            .HasMaxLength(10)
    //            .IsFixedLength()
    //            .HasColumnName("Ref_DomicilioPiso");
    //        entity.Property(e => e.RefEmail)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_email");
    //        entity.Property(e => e.RefEstadoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_EstadoClave");
    //        entity.Property(e => e.RefFechaNacimiento).HasColumnName("Ref_FechaNacimiento");
    //        entity.Property(e => e.RefIdActividadPrincipal).HasColumnName("Ref_IdActividadPrincipal");
    //        entity.Property(e => e.RefIdPersona).HasColumnName("Ref_IdPersona");
    //        entity.Property(e => e.RefInterno).HasColumnName("Ref_Interno");
    //        entity.Property(e => e.RefNroDocumento).HasColumnName("Ref_NroDocumento");
    //        entity.Property(e => e.RefRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_RazonSocial");
    //        entity.Property(e => e.RefTelefonos)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_Telefonos");
    //        entity.Property(e => e.RefTipoClave)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_TipoClave");
    //        entity.Property(e => e.RefTipoDocumento)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_TipoDocumento");
    //        entity.Property(e => e.RefTipoPersona)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("Ref_TipoPersona");
    //        entity.Property(e => e.SrtlocalidadInterno).HasColumnName("SRTLocalidadInterno");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Vinculado)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VRefVisitasIncumplimientosMotivo>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vRefVisitasIncumplimientosMotivos");

    //        entity.Property(e => e.Categoria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.CategoriaDescripcion)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("_CategoriaDescripcion");
    //        entity.Property(e => e.Descripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Interno).ValueGeneratedOnAdd();
    //        entity.Property(e => e.Normativas)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSiniestro>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestro");

    //        entity.Property(e => e.AfiCuil).HasColumnName("AfiCUIL");
    //        entity.Property(e => e.AfiNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EmpRazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
    //        entity.Property(e => e.PrestadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SiniestroTipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoAccidente)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VSiniestrosEmpleador>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosEmpleador");

    //        entity.Property(e => e.Diagnostico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpCuit).HasColumnName("EmpCUIT");
    //        entity.Property(e => e.Establecimiento).HasMaxLength(162);
    //        entity.Property(e => e.Prestador).IsUnicode(false);
    //        entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.SiniestroCategoria)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.SiniestroFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TipoSiniestro)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.TrabCuil).HasColumnName("TrabCUIL");
    //        entity.Property(e => e.TrabNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VSiniestrosEmpleador250516>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosEmpleador250516");

    //        entity.Property(e => e.Diagnostico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpCuit).HasColumnName("EmpCUIT");
    //        entity.Property(e => e.Establecimiento).HasMaxLength(162);
    //        entity.Property(e => e.Prestador).IsUnicode(false);
    //        entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.SiniestroCategoria)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.SiniestroFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TipoSiniestro)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.TrabCuil).HasColumnName("TrabCUIL");
    //        entity.Property(e => e.TrabNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VSiniestrosEmpleador250529>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosEmpleador250529");

    //        entity.Property(e => e.Diagnostico)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpCuit).HasColumnName("EmpCUIT");
    //        entity.Property(e => e.Establecimiento).HasMaxLength(162);
    //        entity.Property(e => e.Prestador).IsUnicode(false);
    //        entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.SiniestroCategoria)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.SiniestroFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TipoSiniestro)
    //            .HasMaxLength(50)
    //            .IsFixedLength();
    //        entity.Property(e => e.TrabCuil).HasColumnName("TrabCUIL");
    //        entity.Property(e => e.TrabNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VSiniestrosEmpleadorInstancia>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosEmpleadorInstancias");

    //        entity.Property(e => e.ComentarioInstancia)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstadoInstancia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaHoraInstancia).HasColumnType("datetime");
    //        entity.Property(e => e.Id).ValueGeneratedOnAdd();
    //        entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TipoInstancia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSiniestrosEmpleadorInstancias250516>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosEmpleadorInstancias250516");

    //        entity.Property(e => e.ComentarioInstancia)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstadoInstancia)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.FechaHoraInstancia).HasColumnType("datetime");
    //        entity.Property(e => e.Id).ValueGeneratedOnAdd();
    //        entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.TipoInstancia)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSiniestrosWeb>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosWeb");

    //        entity.Property(e => e.AgenteCausanteEp)
    //            .HasMaxLength(500)
    //            .IsUnicode(false)
    //            .HasColumnName("AgenteCausanteEP");
    //        entity.Property(e => e.AgenteMaterialAt)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AgenteMaterialEp)
    //            .HasMaxLength(500)
    //            .IsUnicode(false)
    //            .HasColumnName("AgenteMaterialEP");
    //        entity.Property(e => e.ApellidoNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cie10)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("CIE10");
    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.Ciiudetalle)
    //            .HasMaxLength(256)
    //            .IsUnicode(false)
    //            .HasColumnName("CIIUDetalle");
    //        entity.Property(e => e.Cronico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.DescripcionCie10)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("DescripcionCIE10");
    //        entity.Property(e => e.EstProvDescr)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Establecimiento)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstablecimientoIdSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstablecimientoLocalidad)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstablecimientoLocalidadDescripcion)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ExpedienteCcmm).HasColumnName("ExpedienteCCMM");
    //        entity.Property(e => e.FechaAltaMedica)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaDenuncia)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaDictamen)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaNacimiento)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaOcurrencia)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FormaAccidente)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.LocalidadOcurrencia)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.LocalidadOcurrenciaDesc)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ModalidadDenuncia)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.NaturalezaLesion1)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NaturalezaLesion2)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NaturalezaLesion3)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProvinciaOcurrenciaDes)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Roam)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("ROAM");
    //        entity.Property(e => e.SiniestroCodigo)
    //            .HasMaxLength(18)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoIncapacidad)
    //            .HasMaxLength(4)
    //            .IsFixedLength();
    //        entity.Property(e => e.TomaConocimientoFecha)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ZonaAfectadaAt)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ZonaAfectadaEp)
    //            .HasMaxLength(500)
    //            .IsUnicode(false)
    //            .HasColumnName("ZonaAfectadaEP");
    //    });

    //    modelBuilder.Entity<VSiniestrosWeb230925>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSiniestrosWeb230925");

    //        entity.Property(e => e.AgenteCausanteEp)
    //            .HasMaxLength(500)
    //            .IsUnicode(false)
    //            .HasColumnName("AgenteCausanteEP");
    //        entity.Property(e => e.AgenteMaterialAt)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.AgenteMaterialEp)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ApellidoNombre)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Categoria)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.Cie10)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("CIE10");
    //        entity.Property(e => e.CiiuDetalle)
    //            .HasMaxLength(256)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cronico)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Diagnostico1)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Diagnostico2)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Diagnostico3)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.EnteCcmm)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Establecimiento)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.EstablecimientoIdSrt)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstablecimientoLocalidadDescripcion)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstablecimientoMu)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EstablecimientoProvinciaDesc)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaAltaMedica)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaDenuncia)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaDictamen)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaNac)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("FechaNAC");
    //        entity.Property(e => e.FechaOcurrencia)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FechaTomaConocimiento)
    //            .HasMaxLength(10)
    //            .IsUnicode(false);
    //        entity.Property(e => e.FormaAccidente)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Gravedad)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.LocalidadOcurrencia)
    //            .HasMaxLength(10)
    //            .IsFixedLength();
    //        entity.Property(e => e.LocalidadOcurrenciaDesc)
    //            .HasMaxLength(200)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ModalidadDenuncia)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.NaturalezaLesion1)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NaturalezaLesion2)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.NaturalezaLesion3)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PrestadorInicial)
    //            .HasMaxLength(127)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProvinciaOcurrenciaDes)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RazonSocial)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.Reingreso).HasColumnType("datetime");
    //        entity.Property(e => e.Roam)
    //            .HasMaxLength(4)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(30)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoIncapacidad)
    //            .HasMaxLength(4)
    //            .IsFixedLength();
    //        entity.Property(e => e.ZonaAfectadaAt)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ZonaAfectadaEp)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSrtcomisionesMedica>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTComisionesMedicas");

    //        entity.Property(e => e.Asdireccion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("ASDIRECCION");
    //        entity.Property(e => e.Asidlocalidad).HasColumnName("ASIDLOCALIDAD");
    //        entity.Property(e => e.Codigo)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .HasColumnName("CODIGO");
    //        entity.Property(e => e.Homologa).HasColumnName("HOMOLOGA");
    //        entity.Property(e => e.Idprovincia).HasColumnName("IDPROVINCIA");
    //        entity.Property(e => e.Latitud).HasColumnName("LATITUD");
    //        entity.Property(e => e.Longitud).HasColumnName("LONGITUD");
    //        entity.Property(e => e.Nombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("NOMBRE");
    //        entity.Property(e => e.SrtlNombre)
    //            .HasMaxLength(47)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTL_NOMBRE");
    //        entity.Property(e => e.SrtpNombre)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTP_NOMBRE");
    //        entity.Property(e => e.Tramitemedico).HasColumnName("TRAMITEMEDICO");
    //    });

    //    modelBuilder.Entity<VSrtformularios771>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTFormularios771");

    //        entity.Property(e => e.Alta).HasColumnType("datetime");
    //        entity.Property(e => e.Modificacion).HasColumnType("datetime");
    //        entity.Property(e => e.Observacion)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Tipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSrtloteAvisoObra>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTLoteAvisoObra");

    //        entity.Property(e => e.ArchivoDescripcion)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("_ArchivoDescripcion");
    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ArchivoNombre");
    //        entity.Property(e => e.AviObrEmpleadorCuit).HasColumnName("AviObr_EmpleadorCUIT");
    //        entity.Property(e => e.AviObrEmpleadorRazonSocial)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("AviObr_EmpleadorRazonSocial");
    //        entity.Property(e => e.AviObrPlantas).HasColumnName("AviObr_Plantas");
    //        entity.Property(e => e.AviObrSuperficie).HasColumnName("AviObr_Superficie");
    //        entity.Property(e => e.Direccion)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_Direccion");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado1)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("_Estado");
    //        entity.Property(e => e.Registro).IsUnicode(false);
    //        entity.Property(e => e.Registro1)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false)
    //            .HasColumnName("_Registro");
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSrtloteDemandasJudiciale>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTLoteDemandasJudiciales");

    //        entity.Property(e => e.ArchivoDescripcion)
    //            .HasMaxLength(25)
    //            .IsUnicode(false)
    //            .HasColumnName("_ArchivoDescripcion");
    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ArchivoNombre");
    //        entity.Property(e => e.DemJudActJudExpedienteNro)
    //            .HasMaxLength(18)
    //            .IsUnicode(false)
    //            .HasColumnName("DemJudActJud_ExpedienteNro");
    //        entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado1)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("_Estado");
    //        entity.Property(e => e.ModificacionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSrtloteInvestigacionAt>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTLoteInvestigacionAT");

    //        entity.Property(e => e.ArchivoDescripcion)
    //            .HasMaxLength(66)
    //            .IsUnicode(false)
    //            .HasColumnName("_ArchivoDescripcion");
    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ArchivoNombre");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado1)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("_Estado");
    //        entity.Property(e => e.InvAtDenunciaNumero).HasColumnName("InvAT_DenunciaNumero");
    //        entity.Property(e => e.InvAtRoamanio).HasColumnName("InvAT_ROAMAnio");
    //        entity.Property(e => e.InvAtRoamnumero).HasColumnName("InvAT_ROAMNumero");
    //        entity.Property(e => e.InvAtSiniestroNumero).HasColumnName("InvAT_SiniestroNumero");
    //        entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Roam)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ROAM");
    //    });

    //    modelBuilder.Entity<VSrtlotePese>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTLotePESE");

    //        entity.Property(e => e.ArchivoDescripcion)
    //            .HasMaxLength(85)
    //            .IsUnicode(false)
    //            .HasColumnName("_ArchivoDescripcion");
    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ArchivoNombre");
    //        entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado1)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("_Estado");
    //        entity.Property(e => e.ModificacionFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.PesecarCasoNumero).HasColumnName("PESECar_CasoNumero");
    //        entity.Property(e => e.PesecarEmpleadorCuit).HasColumnName("PESECar_EmpleadorCUIT");
    //        entity.Property(e => e.PesecarEmpleadorRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("PESECar_EmpleadorRazonSocial");
    //        entity.Property(e => e.PesecarMuestraNumero).HasColumnName("PESECar_MuestraNumero");
    //        entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(1000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSrtloteVisita>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTLoteVisitas");

    //        entity.Property(e => e.ArchivoDescripcion)
    //            .HasMaxLength(84)
    //            .IsUnicode(false)
    //            .HasColumnName("_ArchivoDescripcion");
    //        entity.Property(e => e.ArchivoNombre)
    //            .HasMaxLength(4000)
    //            .HasColumnName("_ArchivoNombre");
    //        entity.Property(e => e.EmpresaCuit).HasColumnName("_EmpresaCUIT");
    //        entity.Property(e => e.EstablecimientoNumero).HasColumnName("_EstablecimientoNumero");
    //        entity.Property(e => e.Estado)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //        entity.Property(e => e.Estado1)
    //            .HasMaxLength(9)
    //            .IsUnicode(false)
    //            .HasColumnName("_Estado");
    //        entity.Property(e => e.Registro)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RegistroTipo)
    //            .HasMaxLength(2)
    //            .IsUnicode(false);
    //        entity.Property(e => e.VisitaNro).HasColumnName("_VisitaNro");
    //    });

    //    modelBuilder.Entity<VSrtpolizaMovimiento>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSRTPolizaMovimientos");

    //        entity.Property(e => e.OperacionFecha).HasColumnType("datetime");
    //        entity.Property(e => e.SrtpdmDescripcionbreve)
    //            .HasMaxLength(13)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTPDM_DESCRIPCIONBREVE");
    //        entity.Property(e => e.SrtpolizaInterno).HasColumnName("SRTPolizaInterno");
    //    });

    //    modelBuilder.Entity<VSvccActividad>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_Actividad");

    //        entity.Property(e => e.SvccPueCiuo).HasColumnName("SVCC_Pue_CIUO");
    //        entity.Property(e => e.SvccPueNombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false)
    //            .HasColumnName("SVCC_Pue_Nombre");
    //        entity.Property(e => e.SvccSecCiiu).HasColumnName("SVCC_Sec_CIIU");
    //        entity.Property(e => e.SvccSecNombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false)
    //            .HasColumnName("SVCC_Sec_Nombre");
    //        entity.Property(e => e.SvccSusNombreComercial)
    //            .HasMaxLength(500)
    //            .IsUnicode(false)
    //            .HasColumnName("SVCC_Sus_NombreComercial");
    //    });

    //    modelBuilder.Entity<VSvccElementoProteccion>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_ElementoProteccion");

    //        entity.Property(e => e.SrtsvccteppDescripcion)
    //            .HasMaxLength(35)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTEPP_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccEmpresaTercerizadum>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_EmpresaTercerizada");

    //        entity.Property(e => e.Ciiu).HasColumnName("CIIU");
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.RefEstDescripcion)
    //            .IsUnicode(false)
    //            .HasColumnName("RefEst_Descripcion");
    //    });

    //    modelBuilder.Entity<VSvccEquipoRadiologico>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_EquipoRadiologico");

    //        entity.Property(e => e.Actividad)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Marca)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Modelo)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PotenciaEquipoKvp).HasColumnName("PotenciaEquipoKVP");
    //        entity.Property(e => e.RadioisotopoFuente)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefSvccmetDosDescripcion)
    //            .HasMaxLength(45)
    //            .IsUnicode(false)
    //            .HasColumnName("RefSVCCMetDos_Descripcion");
    //        entity.Property(e => e.RefSvcctipDosDescripcion)
    //            .HasMaxLength(15)
    //            .IsUnicode(false)
    //            .HasColumnName("RefSVCCTipDos_Descripcion");
    //        entity.Property(e => e.SrtsvcctceDescripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTCE_DESCRIPCION");
    //        entity.Property(e => e.SrtsvcctmpiDescripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTMPI_DESCRIPCION");
    //        entity.Property(e => e.SrtsvcctteDescripcion)
    //            .HasMaxLength(17)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTTE_DESCRIPCION");
    //        entity.Property(e => e.SrtsvccttfeDescripcion)
    //            .HasMaxLength(15)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTTFE_Descripcion");
    //        entity.Property(e => e.SrtsvccttrDescripcion)
    //            .HasMaxLength(29)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTTR_DESCRIPCION");
    //        entity.Property(e => e.SvccDosCantidadDePersonal).HasColumnName("SVCC_Dos_CantidadDePersonal");
    //        entity.Property(e => e.SvccDosCuitResponsable).HasColumnName("SVCC_Dos_CuitResponsable");
    //        entity.Property(e => e.SvccDosFechaInsert).HasColumnName("SVCC_Dos_FechaInsert");
    //        entity.Property(e => e.SvccDosIdDosimetria).HasColumnName("SVCC_Dos_IdDosimetria");
    //        entity.Property(e => e.SvccDosIdMetodoDosimetria).HasColumnName("SVCC_Dos_IdMetodoDosimetria");
    //        entity.Property(e => e.SvccDosIdTipoDosimetria).HasColumnName("SVCC_Dos_IdTipoDosimetria");
    //    });

    //    modelBuilder.Entity<VSvccEstablecimientoDeclarado>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_EstablecimientoDeclarado");

    //        entity.Property(e => e.DescripcionActividad)
    //            .HasMaxLength(2000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Mail)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefEstDescripcion)
    //            .IsUnicode(false)
    //            .HasColumnName("RefEst_Descripcion");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(25)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VSvccEstudioAmbiental>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_EstudioAmbiental");

    //        entity.Property(e => e.MetodologiaEmpleada)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtsvcctfDescripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTF_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccEstudioBiologico>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_EstudioBiologico");

    //        entity.Property(e => e.AnalisisEstudiosComplementacion)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtsvcctfDescripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTF_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccExamenMedico>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_ExamenMedico");

    //        entity.Property(e => e.SrtsvccemDescripcion)
    //            .HasMaxLength(19)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCEM_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccMedidaPreventiva>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_MedidaPreventiva");

    //        entity.Property(e => e.SrtsvcctmpDescripcion)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTMP_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccPresentacionUltimo>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_PresentacionUltimos");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.Observaciones).IsUnicode(false);
    //        entity.Property(e => e.SrtsvcctmoPDescripcion)
    //            .HasMaxLength(24)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTMoP_DESCRIPCION");
    //        entity.Property(e => e.UltimaConfirmacionInterno).HasColumnName("_UltimaConfirmacionInterno");
    //        entity.Property(e => e.VEmplRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("vEmpl_RazonSocial");
    //    });

    //    modelBuilder.Entity<VSvccPuestoAfectado>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_PuestoAfectado");

    //        entity.Property(e => e.DescripcionActividad)
    //            .HasMaxLength(300)
    //            .IsUnicode(false);
    //        entity.Property(e => e.DescripcionEstudios)
    //            .HasMaxLength(150)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SvccPueCiuo).HasColumnName("SVCC_Pue_CIUO");
    //        entity.Property(e => e.SvccPueNombre)
    //            .HasMaxLength(150)
    //            .IsUnicode(false)
    //            .HasColumnName("SVCC_Pue_Nombre");
    //    });

    //    modelBuilder.Entity<VSvccResponsable>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_Responsable");

    //        entity.Property(e => e.Matricula)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SrtsvcctcDescripcion)
    //            .HasMaxLength(10)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTC_DESCRIPCION");
    //        entity.Property(e => e.SrtsvcctrDescripcion)
    //            .HasMaxLength(21)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTR_DESCRIPCION");
    //        entity.Property(e => e.SrtsvccttprDescripcion)
    //            .HasMaxLength(39)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTTPR_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccSustancium>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_Sustancia");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.NombreComercial)
    //            .HasMaxLength(500)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RefEstDescripcion)
    //            .IsUnicode(false)
    //            .HasColumnName("RefEst_Descripcion");
    //        entity.Property(e => e.SrtsvcctsDescripcion)
    //            .HasMaxLength(249)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTS_DESCRIPCION");
    //        entity.Property(e => e.SrtsvcctumDescripcion)
    //            .HasMaxLength(5)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTUM_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VSvccTrabajador>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_Trabajador");

    //        entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
    //        entity.Property(e => e.RefEstDescripcion)
    //            .IsUnicode(false)
    //            .HasColumnName("RefEst_Descripcion");
    //        entity.Property(e => e.SvccEstDecIdEstablecimientoEmpresa).HasColumnName("SVCC_EstDec_IdEstablecimientoEmpresa");
    //    });

    //    modelBuilder.Entity<VSvccUtilizacion>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vSVCC_Utilizacion");

    //        entity.Property(e => e.SrtsvcctmeDescripcion)
    //            .HasMaxLength(25)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTME_DESCRIPCION");
    //        entity.Property(e => e.SrtsvcctuoDescripcion)
    //            .HasMaxLength(34)
    //            .IsUnicode(false)
    //            .HasColumnName("SRTSVCCTUO_DESCRIPCION");
    //    });

    //    modelBuilder.Entity<VVisita>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vVisitas");

    //        entity.Property(e => e.Actividad)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Correo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
    //        entity.Property(e => e.EstabDescripcion).HasColumnName("_EstabDescripcion");
    //        entity.Property(e => e.Observaciones).HasColumnType("text");
    //        entity.Property(e => e.PersonaContactada)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PreventorCuit).HasColumnName("PreventorCUIT");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.VEmplRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("vEmpl_RazonSocial");
    //        entity.Property(e => e.VPrevRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("vPrev_RazonSocial");
    //    });

    //    modelBuilder.Entity<VVisitasIncumplimiento>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vVisitasIncumplimientos");

    //        entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
    //        entity.Property(e => e.EstabDescripcion).HasColumnName("_EstabDescripcion");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(3000)
    //            .IsUnicode(false);
    //        entity.Property(e => e.VEmplRazonSocial)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("vEmpl_RazonSocial");
    //        entity.Property(e => e.VRefVisIncMotCategoria)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("vRefVisIncMot_Categoria");
    //        entity.Property(e => e.VRefVisIncMotCategoriaDescripcion)
    //            .HasMaxLength(12)
    //            .IsUnicode(false)
    //            .HasColumnName("vRefVisIncMot_CategoriaDescripcion");
    //        entity.Property(e => e.VRefVisIncMotCodigo).HasColumnName("vRefVisIncMot_Codigo");
    //        entity.Property(e => e.VRefVisIncMotDescripcion)
    //            .HasMaxLength(255)
    //            .IsUnicode(false)
    //            .HasColumnName("vRefVisIncMot_Descripcion");
    //        entity.Property(e => e.VRefVisIncMotNormativas)
    //            .HasMaxLength(127)
    //            .IsUnicode(false)
    //            .HasColumnName("vRefVisIncMot_Normativas");
    //    });

    //    modelBuilder.Entity<VersionElemento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("VersionElemento");

    //        entity.Property(e => e.Caracteristica)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VersionItem>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno);

    //        entity.ToTable("VersionItem");

    //        entity.Property(e => e.Caracteristica)
    //            .HasMaxLength(1000)
    //            .IsFixedLength();
    //        entity.Property(e => e.Comentario)
    //            .HasMaxLength(2000)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<VersionNumero>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("PK_ARTVersion");

    //        entity.ToTable("VersionNumero");

    //        entity.Property(e => e.Caracteristicas)
    //            .HasMaxLength(4000)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<ViewConsultaCcmm>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("View_ConsultaCCMM");

    //        entity.Property(e => e.CcmmcasEstado).HasColumnName("CCMMCas_Estado");
    //        entity.Property(e => e.CcmmcasInterno).HasColumnName("CCMMCas_Interno");
    //        entity.Property(e => e.CcmmcasMotivoCodigo).HasColumnName("CCMMCas_MotivoCodigo");
    //        entity.Property(e => e.CcmmcasTipValDanAcuHomoNotificacionFecha).HasColumnName("CCMMCasTipValDan_AcuHomoNotificacionFecha");
    //        entity.Property(e => e.CcmmcasTipValDanAcuHomoPagoFecha).HasColumnName("CCMMCasTipValDan_AcuHomoPagoFecha");
    //        entity.Property(e => e.CcmmcasTipValDanAudHomoFechaHora)
    //            .HasColumnType("datetime")
    //            .HasColumnName("CCMMCasTipValDan_AudHomoFechaHora");
    //        entity.Property(e => e.CcmmcasTipValDanAudHomoMontoHomologado).HasColumnName("CCMMCasTipValDan_AudHomoMontoHomologado");
    //        entity.Property(e => e.CcmmcasTipValDanJunMediAcuerdo)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength()
    //            .HasColumnName("CCMMCasTipValDan_JunMediAcuerdo");
    //        entity.Property(e => e.CcmmcasTipValDanJunMediFecha).HasColumnName("CCMMCasTipValDan_JunMediFecha");
    //        entity.Property(e => e.CcmmcasTipValDanJunMediLetrado)
    //            .HasMaxLength(100)
    //            .IsUnicode(false)
    //            .HasColumnName("CCMMCasTipValDan_JunMediLetrado");
    //        entity.Property(e => e.CcmmcasTipoCodigo).HasColumnName("CCMMCas_TipoCodigo");
    //        entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
    //        entity.Property(e => e.DenAfiNombre)
    //            .HasMaxLength(100)
    //            .HasColumnName("Den_AfiNombre");
    //        entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
    //        entity.Property(e => e.DenEmpRazonSocial)
    //            .HasMaxLength(100)
    //            .HasColumnName("Den_EmpRazonSocial");
    //        entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
    //        entity.Property(e => e.SiniestroFechaHora).HasColumnType("datetime");
    //        entity.Property(e => e.SiniestroTipo).HasMaxLength(1);
    //        entity.Property(e => e.SrtpolNumero).HasColumnName("SRTPol_Numero");
    //    });

    //    modelBuilder.Entity<Visita>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("Vis_PorInterno");

    //        entity.Property(e => e.Actividad)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Correo)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
    //        entity.Property(e => e.Observaciones).HasColumnType("text");
    //        entity.Property(e => e.PersonaContactada)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.PreventorCuit).HasColumnName("PreventorCUIT");
    //        entity.Property(e => e.Telefono)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VisitasIncumplimiento>(entity =>
    //    {
    //        entity.HasKey(e => e.Interno).HasName("VisInc_PorInterno");

    //        entity.HasIndex(e => new { e.EmpresaCuit, e.EstablecimientoNumero }, "VisInc_PorEmpresaCUIT");

    //        entity.HasIndex(e => e.VisitasInterno, "VisInc_PorVisitasInterno");

    //        entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
    //        entity.Property(e => e.Observaciones)
    //            .HasMaxLength(3000)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<VwAtencionAlPublico>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToView("vw_AtencionAlPublico");

    //        entity.Property(e => e.AfiliadoComentario)
    //            .HasMaxLength(500)
    //            .IsFixedLength();
    //        entity.Property(e => e.Apertura).HasColumnType("datetime");
    //        entity.Property(e => e.CategoriaDescripcion)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Cierre).HasColumnType("datetime");
    //        entity.Property(e => e.ContactoNombre)
    //            .HasMaxLength(100)
    //            .IsUnicode(false);
    //        entity.Property(e => e.MedioDireccion)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.TemaDescripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //        entity.Property(e => e.TipoTramiteDescripcion)
    //            .HasMaxLength(100)
    //            .IsFixedLength();
    //    });

    //    modelBuilder.Entity<XC1>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("xC1");

    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<XC2>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("xC2");

    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<XC3>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("xC3");

    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<XC4>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("xC4");

    //        entity.Property(e => e.CodConcepto)
    //            .HasMaxLength(3)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<XDeterminativa>(entity =>
    //    {
    //        entity
    //            .HasNoKey()
    //            .ToTable("xDeterminativa");

    //        entity.Property(e => e.OrigRect)
    //            .HasMaxLength(1)
    //            .IsUnicode(false)
    //            .IsFixedLength();
    //    });

    //    OnModelCreatingPartial(modelBuilder);
    //}

    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
