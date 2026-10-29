using core.Models.CertificadosCoberturaLog;
using core.Models.Common;
using core.Models.Denuncias;
using core.Models.FormulariosRAR;
using core.Models.FormulariosRGRL;
using core.Models.Otros;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Text;

namespace core.Models;

public partial class APIArtDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;
    private List<Dictionary<string, object>> cambioDatos = new();

    public APIArtDbContext(DbContextOptions<APIArtDbContext> options, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirst("userId")?.Value ?? "System";

        foreach (var entry in ChangeTracker.Entries<AuditableModel>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.Now;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.UpdatedAt = null;
                    //entry.Entity.GUID = Guid.NewGuid();
                    RegistrarAuditoriaDatos(entry, userId, EntityState.Added);

                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.Now;
                    entry.Entity.UpdatedBy = userId;
                    RegistrarAuditoriaDatos(entry, userId, EntityState.Modified);

                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.DeletedAt = DateTime.Now;
                    entry.Entity.DeletedBy = userId;
                    RegistrarAuditoriaDatos(entry, userId, EntityState.Modified);

                    break;
            }
        }

        var ret = await base.SaveChangesAsync(cancellationToken);

        //Envio las auditorias
        //if (!Debugger.IsAttached)
        await GrabarAuditorias();

        return ret;
    }

    #region DbSet

    public virtual DbSet<AfiTransferenciaDetalleDium> AfiTransferenciaDetalleDia { get; set; }

    public virtual DbSet<AfiTransferenciaTotalDium> AfiTransferenciaTotalDia { get; set; }

    public virtual DbSet<AfiliadoCuentaCorriente> AfiliadoCuentaCorrientes { get; set; }

    public virtual DbSet<AfiliadoDato> AfiliadoDatos { get; set; }

    public virtual DbSet<AfipArchivo> AfipArchivos { get; set; }

    public virtual DbSet<AfipArchivoNomina> AfipArchivoNominas { get; set; }

    public virtual DbSet<AfipArchivoDeterminativa> AfipArchivoDeterminativas { get; set; }

    public virtual DbSet<AfipArchivoTransferencia> AfipArchivoTransferencias { get; set; }

    public virtual DbSet<AfipNomina> AfipNominas { get; set; }

    public virtual DbSet<AfipDeterminativa> AfipDeterminativas { get; set; }

    public virtual DbSet<AfipDeterminativaOr> AfipDeterminativaOrs { get; set; }

    public virtual DbSet<AfipTransferencia> AfipTransferencias { get; set; }

    public virtual DbSet<AfipTransferenciasFecha> AfipTransferenciasFechas { get; set; }

    public virtual DbSet<AfipTransferenciasFecha2> AfipTransferenciasFecha2s { get; set; }

    public virtual DbSet<AfiprelacionesLaborale> AfiprelacionesLaborales { get; set; }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<AuditoriaArchivo> AuditoriaArchivos { get; set; }

    public virtual DbSet<AuditoriaArchivosDetalle> AuditoriaArchivosDetalles { get; set; }

    public virtual DbSet<AuditoriaDetalle> AuditoriaDetalles { get; set; }

    public virtual DbSet<Auditorium> Auditoria { get; set; }

    public virtual DbSet<AutDocumento> AutDocumentos { get; set; }

    public virtual DbSet<AutDocumentoConexion> AutDocumentoConexions { get; set; }

    public virtual DbSet<AutDocumentoSector> AutDocumentoSectors { get; set; }

    public virtual DbSet<AutDocumentoTarea> AutDocumentoTareas { get; set; }

    public virtual DbSet<AutParametro> AutParametros { get; set; }

    public virtual DbSet<AutTarea> AutTareas { get; set; }

    //public virtual DbSet<Aux> Auxes { get; set; }

    public virtual DbSet<AvisoObra> AvisoObras { get; set; }

    public virtual DbSet<CantidadesAgrupadasCiiu> CantidadesAgrupadasCiius { get; set; }

    public virtual DbSet<CantidadesEstablecimientosProvincium> CantidadesEstablecimientosProvincia { get; set; }

    public virtual DbSet<CantidadesMontosPresupuestado> CantidadesMontosPresupuestados { get; set; }

    public virtual DbSet<Capacitacione> Capacitaciones { get; set; }

    public virtual DbSet<CapacitacionesEmpleador> CapacitacionesEmpleadors { get; set; }

    public virtual DbSet<CapacitacionesPregunta> CapacitacionesPreguntas { get; set; }

    public virtual DbSet<CapacitacionesUsuario> CapacitacionesUsuarios { get; set; }

    public virtual DbSet<Ccmmcaso> Ccmmcasos { get; set; }

    public virtual DbSet<CcmmcasosAdjunto> CcmmcasosAdjuntos { get; set; }

    public virtual DbSet<CcmmcasosCaratulaExpediente> CcmmcasosCaratulaExpedientes { get; set; }

    public virtual DbSet<CcmmcasosTipoDeterminacionIncapacidad> CcmmcasosTipoDeterminacionIncapacidads { get; set; }

    public virtual DbSet<CcmmcasosTipoValoracionDanio> CcmmcasosTipoValoracionDanios { get; set; }

    public virtual DbSet<Conciliadore> Conciliadores { get; set; }

    public virtual DbSet<CtaCtePago> CtaCtePagos { get; set; }

    public virtual DbSet<CtaCteRetencione> CtaCteRetenciones { get; set; }

    public virtual DbSet<CtaCteTiposPago> CtaCteTiposPagos { get; set; }

    public virtual DbSet<CtaCteTiposRetencion> CtaCteTiposRetencions { get; set; }

    public virtual DbSet<Cuestionario> Cuestionarios { get; set; }

    public virtual DbSet<DemandasJudiciale> DemandasJudiciales { get; set; }

    public virtual DbSet<DemandasJudicialesActuacionesJudiciale> DemandasJudicialesActuacionesJudiciales { get; set; }

    public virtual DbSet<DemandasJudicialesActuacionesProfesionale> DemandasJudicialesActuacionesProfesionales { get; set; }

    public virtual DbSet<DemandasJudicialesConciliacion> DemandasJudicialesConciliacions { get; set; }

    public virtual DbSet<DenunciaInstanciaAuditorium> DenunciaInstanciaAuditoria { get; set; }

    public virtual DbSet<DenunciaInstanciaImagen> DenunciaInstanciaImagenes { get; set; }

    public virtual DbSet<DenunciaInstanciaReingreso> DenunciaInstanciaReingresos { get; set; }

    public virtual DbSet<DenunciaInstanciaReintegro> DenunciaInstanciaReintegros { get; set; }

    public virtual DbSet<DenunciaInstanciaReintegroDetalle> DenunciaInstanciaReintegroDetalles { get; set; }

    public virtual DbSet<DenunciaInstancia> DenunciaInstancia { get; set; }

    public virtual DbSet<DenunciaSiniestro> DenunciaSiniestro { get; set; }

    public virtual DbSet<DenunciaSiniestroPractica> DenunciaSiniestroPracticas { get; set; }

    public virtual DbSet<Denuncia> Denuncia { get; set; }

    public virtual DbSet<DenunciaCanalIngreso> DenunciaCanalIngreso { get; set; }

    public virtual DbSet<DinerariaCabecera> DinerariaCabeceras { get; set; }

    public virtual DbSet<DinerariaNovedad> DinerariaNovedads { get; set; }

    public virtual DbSet<EmpleadorCuentaCorriente> EmpleadorCuentaCorrientes { get; set; }

    public virtual DbSet<EmpleadorCuentaCorriente2> EmpleadorCuentaCorriente2s { get; set; }

    public virtual DbSet<EmpleadorCuentaCorrienteCompletum> EmpleadorCuentaCorrienteCompleta { get; set; }

    public virtual DbSet<EmpleadorCuentaCorrientePresuntum> EmpleadorCuentaCorrientePresunta { get; set; }

    public virtual DbSet<EmpleadorTrabajador> EmpleadorTrabajadores { get; set; }

    public virtual DbSet<EnfermedadReclamadum> EnfermedadReclamada { get; set; }

    public virtual DbSet<ExamenesPeriodico> ExamenesPeriodicos { get; set; }

    public virtual DbSet<ExamenesPeriodicosTrabajadore> ExamenesPeriodicosTrabajadores { get; set; }

    public virtual DbSet<ExamenesPeriodicosTrabajadoresAdjunto> ExamenesPeriodicosTrabajadoresAdjuntos { get; set; }

    public virtual DbSet<ExamenesPeriodicosTrabajadoresExamene> ExamenesPeriodicosTrabajadoresExamenes { get; set; }

    public virtual DbSet<Formulario> Formularios { get; set; }

    public virtual DbSet<Formularios2> Formularios2s { get; set; }

    public virtual DbSet<FormularioRAR> FormulariosRAR { get; set; }

    public virtual DbSet<FormularioRARDetalle> FormulariosRARDetalle { get; set; }

    //public virtual DbSet<FormulariosRardetalleAgente> FormulariosRardetalleAgentes { get; set; }

    public virtual DbSet<GestionCabecera> GestionCabeceras { get; set; }

    public virtual DbSet<GestionMovimiento> GestionMovimientos { get; set; }

    public virtual DbSet<GestionMovimientoImagen> GestionMovimientoImagens { get; set; }

    public virtual DbSet<GregarTrabajadore> GregarTrabajadores { get; set; }

    public virtual DbSet<InteresesEmpleadoresVencimiento> InteresesEmpleadoresVencimientos { get; set; }

    public virtual DbSet<InvestigacionAt> InvestigacionAts { get; set; }

    public virtual DbSet<InvestigacionAtcausa> InvestigacionAtcausas { get; set; }

    public virtual DbSet<InvestigacionAtcomplementario> InvestigacionAtcomplementarios { get; set; }

    public virtual DbSet<InvestigacionAtentrevista> InvestigacionAtentrevistas { get; set; }

    public virtual DbSet<InvestigacionAtmedida> InvestigacionAtmedidas { get; set; }

    public virtual DbSet<InvestigacionAtsegimiento> InvestigacionAtsegimientos { get; set; }

    public virtual DbSet<Juzgado> Juzgados { get; set; }

    public virtual DbSet<Modulo> Modulos { get; set; }

    public virtual DbSet<Notificacion> Notificaciones { get; set; }

    public virtual DbSet<ObjetoReclamo> ObjetoReclamos { get; set; }

    public virtual DbSet<Pesecaratula> Pesecaratulas { get; set; }

    public virtual DbSet<PesedenunciasIncumplimiento> PesedenunciasIncumplimientos { get; set; }

    public virtual DbSet<Peseigeestablecimiento> Peseigeestablecimientos { get; set; }

    public virtual DbSet<PeseinformeGeneralEmpleador> PeseinformeGeneralEmpleadors { get; set; }

    public virtual DbSet<PeseplanReduccionSiniestralidad> PeseplanReduccionSiniestralidads { get; set; }

    public virtual DbSet<PeseplanVisita> PeseplanVisitas { get; set; }

    public virtual DbSet<PeseseguimientoPr> PeseseguimientoPrs { get; set; }

    public virtual DbSet<PolizaCabecera> PolizaCabeceras { get; set; }

    public virtual DbSet<PolizaDato> PolizaDatos { get; set; }

    public virtual DbSet<PosiblesVisita> PosiblesVisitas { get; set; }

    public virtual DbSet<Pregunta> Preguntas { get; set; }

    public virtual DbSet<Presentacion> Presentaciones { get; set; }

    public virtual DbSet<ProvCajaMovimiento> ProvCajaMovimientos { get; set; }

    public virtual DbSet<ProvCajaProceso> ProvCajaProcesos { get; set; }

    public virtual DbSet<ProvCajaProcesoPago> ProvCajaProcesoPagos { get; set; }

    public virtual DbSet<ProvComprobante> ProvComprobantes { get; set; }

    public virtual DbSet<ProvComprobanteDetalle> ProvComprobanteDetalles { get; set; }

    public virtual DbSet<ProvComprobatePorProvOrdenPago> ProvComprobatePorProvOrdenPagos { get; set; }

    public virtual DbSet<ProvCtaCteEntidadFinanciera> ProvCtaCteEntidadFinancieras { get; set; }

    public virtual DbSet<ProvCtaCteProveedor> ProvCtaCteProveedors { get; set; }

    public virtual DbSet<ProvOrdenPago> ProvOrdenPagos { get; set; }

    public virtual DbSet<ProvOrdenPagoDetalle> ProvOrdenPagoDetalles { get; set; }

    public virtual DbSet<ProvRetencione> ProvRetenciones { get; set; }

    public virtual DbSet<ProveedorCuentaCorriente> ProveedorCuentaCorrientes { get; set; }

    public virtual DbSet<ReclamoConsultaContacto> ReclamoConsultaContactos { get; set; }

    public virtual DbSet<ReclamoConsultaContactoDomicilio> ReclamoConsultaContactoDomicilios { get; set; }

    public virtual DbSet<ReclamoConsultaDetalle> ReclamoConsultaDetalles { get; set; }

    public virtual DbSet<ReclamoConsultaMedio> ReclamoConsultaMedios { get; set; }

    public virtual DbSet<ReclamoConsultaResponder> ReclamoConsultaResponders { get; set; }

    public virtual DbSet<ReclamoConsultum> ReclamoConsulta { get; set; }

    public virtual DbSet<RefAgenteCausante> RefAgenteCausante { get; set; }

    public virtual DbSet<RefAgenteMaterialAsociado> RefAgenteMaterialAsociado { get; set; }

    public virtual DbSet<RefCcmmadjuntosTipo> RefCcmmadjuntosTipos { get; set; }

    public virtual DbSet<RefCcmmmotivo> RefCcmmmotivos { get; set; }

    public virtual DbSet<RefCcmmtipo> RefCcmmtipos { get; set; }

    public virtual DbSet<RefCiiu> RefCiiu { get; set; }

    public virtual DbSet<RefCiiu2> RefCiiu2 { get; set; }

    public virtual DbSet<RefCiiu4> RefCiiu4 { get; set; }

    public virtual DbSet<RefCiiuunDigito> RefCiiuunDigitos { get; set; }

    public virtual DbSet<RefContratosTipo> RefContratosTipos { get; set; }

    public virtual DbSet<RefCronogramaVisita> RefCronogramaVisitas { get; set; }

    public virtual DbSet<RefDenunciaImagenTipo> RefDenunciaImagenTipos { get; set; }

    public virtual DbSet<RefDenunciaNotificacionTipo> RefDenunciaNotificacionTipos { get; set; }

    public virtual DbSet<RefDepartamento> RefDepartamentos { get; set; }

    public virtual DbSet<RefDiagnostico> RefDiagnosticos { get; set; }

    public virtual DbSet<RefEmpleador> RefEmpleadors { get; set; }

    public virtual DbSet<RefEmpleadorRegimene> RefEmpleadorRegimenes { get; set; }

    public virtual DbSet<RefEspecialidad> RefEspecialidads { get; set; }  

    public virtual DbSet<RefEstablecimiento> RefEstablecimiento { get; set; }

    public virtual DbSet<RefEstadoCivil> RefEstadoCivils { get; set; }

    public virtual DbSet<RefEvolucionFfep> RefEvolucionFfeps { get; set; }

    public virtual DbSet<RefExamenesPeriodicosTipo> RefExamenesPeriodicosTipos { get; set; }

    public virtual DbSet<RefInvAtagenteCausante> RefInvAtagenteCausantes { get; set; }

    public virtual DbSet<RefInvAtformaAccidente> RefInvAtformaAccidentes { get; set; }

    public virtual DbSet<RefInvAtnaturalezaLesion> RefInvAtnaturalezaLesions { get; set; }

    public virtual DbSet<RefInvAtzonaCuerpoAfectadum> RefInvAtzonaCuerpoAfectada { get; set; }

    public virtual DbSet<RefLocalidad> RefLocalidad { get; set; }

    public virtual DbSet<RefLocalidad2> RefLocalidad2 { get; set; }

    public virtual DbSet<RefNaturalezaLesion> RefNaturalezaLesions { get; set; }

    public virtual DbSet<RefNomenclador> RefNomencladors { get; set; }

    public virtual DbSet<RefNomenclador2> RefNomenclador2s { get; set; }

    public virtual DbSet<RefNominaTrabajadore> RefNominaTrabajadores { get; set; }

    public virtual DbSet<RefObraSocial> RefObraSocial { get; set; }

    public virtual DbSet<RefObrasTipo> RefObrasTipos { get; set; }

    public virtual DbSet<RefPais> RefPais { get; set; }

    public virtual DbSet<RefPrestador> RefPrestador { get; set; }

    public virtual DbSet<RefPrestadorEspecialidad> RefPrestadorEspecialidads { get; set; }

    public virtual DbSet<RefPrestadorLocacion> RefPrestadorLocacions { get; set; }

    public virtual DbSet<RefPreventor> RefPreventors { get; set; }

    public virtual DbSet<RefPreventorCapitadora> RefPreventorCapitadoras { get; set; }

    public virtual DbSet<RefPreventorZona> RefPreventorZonas { get; set; }

    public virtual DbSet<RefProvCaja> RefProvCajas { get; set; }

    public virtual DbSet<RefProvConcepto> RefProvConceptos { get; set; }

    public virtual DbSet<RefProvEntidadFinanciera> RefProvEntidadFinancieras { get; set; }

    public virtual DbSet<RefProvFormaPago> RefProvFormaPagos { get; set; }

    public virtual DbSet<RefProvMonedum> RefProvMoneda { get; set; }

    public virtual DbSet<RefProvMovimientosTipo> RefProvMovimientosTipos { get; set; }

    public virtual DbSet<RefProvSituacionIva> RefProvSituacionIvas { get; set; }

    public virtual DbSet<RefProvTiposRetencion> RefProvTiposRetencions { get; set; }

    public virtual DbSet<RefProveedor> RefProveedors { get; set; }

    public virtual DbSet<RefProveedorRubro> RefProveedorRubros { get; set; }

    public virtual DbSet<RefProveedorRubroTipo> RefProveedorRubroTipos { get; set; }

    public virtual DbSet<RefProvinciaDepartamento> RefProvinciaDepartamentos { get; set; }

    public virtual DbSet<RefReclamoConsultaOrigen> RefReclamoConsultaOrigens { get; set; }

    public virtual DbSet<RefReclamoConsultaSector> RefReclamoConsultaSectors { get; set; }

    public virtual DbSet<RefReclamoConsultaTema> RefReclamoConsultaTemas { get; set; }

    public virtual DbSet<RefReclamoConsultaTemaCategorium> RefReclamoConsultaTemaCategoria { get; set; }

    public virtual DbSet<RefReclamoConsultaTemaSector> RefReclamoConsultaTemaSectors { get; set; }

    public virtual DbSet<RefReclamoConsultaTipoTramite> RefReclamoConsultaTipoTramites { get; set; }

    public virtual DbSet<RefRelacionesLaboralesMovimiento> RefRelacionesLaboralesMovimientos { get; set; }

    public virtual DbSet<RefRelacionesLaboralesSituacionesBaja> RefRelacionesLaboralesSituacionesBajas { get; set; }

    public virtual DbSet<RefRoam> RefRoam { get; set; }

    public virtual DbSet<RefSector> RefSectors { get; set; }

    public virtual DbSet<RefVisitasIncumplimientosMotivo> RefVisitasIncumplimientosMotivos { get; set; }

    public virtual DbSet<RefZonaCuerpoAfectadum> RefZonaCuerpoAfectada { get; set; }

    public virtual DbSet<RefZonaPreventor> RefZonaPreventors { get; set; }

    public virtual DbSet<ReferenteDato> ReferenteDatos { get; set; }

    public virtual DbSet<ReferenteDomicilio> ReferenteDomicilios { get; set; }

    public virtual DbSet<RelacionesLaborale> RelacionesLaborales { get; set; }

    public virtual DbSet<RespuestaContratista> RespuestasContratista { get; set; }

    public virtual DbSet<RespuestaCuestionario> RespuestasCuestionario { get; set; }

    public virtual DbSet<RespuestaFormulario> RespuestasFormulario { get; set; }

    public virtual DbSet<RespuestasFormularioRel> RespuestasFormularioRel { get; set; }

    public virtual DbSet<RespuestaGremio> RespuestasGremio { get; set; }

    public virtual DbSet<RespuestaResponsable> RespuestasResponsable { get; set; }

    public virtual DbSet<Seccion> Secciones { get; set; }

    public virtual DbSet<Sistema> Sistemas { get; set; }    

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

    public virtual DbSet<TasasUniforme> TasasUniformes { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuariosWeb> UsuariosWebs { get; set; }

    public virtual DbSet<VAfipTransferencia> VAfipTransferencias { get; set; }

    public virtual DbSet<VAvisoObra> VAvisoObras { get; set; }

    public virtual DbSet<VAvisoObraUltimo> VAvisoObraUltimos { get; set; }

    public virtual DbSet<VAvisoObraUltimoConfirmado> VAvisoObraUltimoConfirmados { get; set; }

    public virtual DbSet<VCapitadora> VCapitadoras { get; set; }

    public virtual DbSet<VCapitadoraZona> VCapitadoraZonas { get; set; }

    public virtual DbSet<VCcmmcaso> VCcmmcasos { get; set; }

    public virtual DbSet<VComercializador> VComercializadors { get; set; }

    public virtual DbSet<VComercializadorCuentaCorriente> VComercializadorCuentaCorrientes { get; set; }

    public virtual DbSet<VComercializadorCuentaCorrienteResuman> VComercializadorCuentaCorrienteResumen { get; set; }

    public virtual DbSet<VComercializadorPeriodosPago> VComercializadorPeriodosPagos { get; set; }

    public virtual DbSet<VDdjjafiliado> VDdjjafiliados { get; set; }

    public virtual DbSet<VDdjjempresa> VDdjjempresas { get; set; }

    public virtual DbSet<VDemandasJudiciale> VDemandasJudiciales { get; set; }

    public virtual DbSet<VDenunciaInvestigacionesAt> VDenunciaInvestigacionesAts { get; set; }

    public virtual DbSet<VEmpleador> VEmpleadores { get; set; }

    public virtual DbSet<VEmpleadorDdjj> VEmpleadoresDdjjs { get; set; }

    public virtual DbSet<VEmpleadorPagosComercializador> VEmpleadorPagosComercializadores { get; set; }

    public virtual DbSet<VExamenesPeriodico> VExamenesPeriodicos { get; set; }

    public virtual DbSet<VExamenesPeriodicosTrabajadore> VExamenesPeriodicosTrabajadores { get; set; }

    public virtual DbSet<VExamenesPeriodicosTrabajadoresExamene> VExamenesPeriodicosTrabajadoresExamenes { get; set; }

    public virtual DbSet<VFirmante> VFirmantes { get; set; }

    public virtual DbSet<VFormulariosRar> VFormulariosRars { get; set; }

    public virtual DbSet<VPesecaratula> VPesecaratulas { get; set; }

    public virtual DbSet<VPoliza> VPolizas { get; set; }

    public virtual DbSet<VPrestador> VPrestadors { get; set; }

    public virtual DbSet<VPreventor> VPreventors { get; set; }

    public virtual DbSet<VProvCtaCteProveedor> VProvCtaCteProveedors { get; set; }

    public virtual DbSet<VProvEntidadFinanciera> VProvEntidadFinancieras { get; set; }

    public virtual DbSet<VProveedor> VProveedors { get; set; }

    public virtual DbSet<VRefEmpleadorRegimene> VRefEmpleadorRegimenes { get; set; }

    public virtual DbSet<VRefEstablecimiento> VRefEstablecimientos { get; set; }

    public virtual DbSet<VRefVisitasIncumplimientosMotivo> VRefVisitasIncumplimientosMotivos { get; set; }

    public virtual DbSet<VSiniestro> VSiniestros { get; set; }

    public virtual DbSet<VSiniestrosEmpleador> VSiniestrosEmpleadors { get; set; }

    public virtual DbSet<VSiniestrosEmpleadorInstancia> VSiniestrosEmpleadorInstancias { get; set; }

    public virtual DbSet<VSiniestrosWeb> VSiniestrosWebs { get; set; }

    public virtual DbSet<VVisita> VVisitas { get; set; }

    public virtual DbSet<VVisitasIncumplimiento> VVisitasIncumplimientos { get; set; }

    public virtual DbSet<VersionElemento> VersionElementos { get; set; }

    public virtual DbSet<VersionItem> VersionItems { get; set; }

    public virtual DbSet<VersionNumero> VersionNumeros { get; set; }

    public virtual DbSet<ViewConsultaCcmm> ViewConsultaCcmms { get; set; }

    public virtual DbSet<Visita> Visitas { get; set; }

    public virtual DbSet<VisitasIncumplimiento> VisitasIncumplimientos { get; set; }

    public virtual DbSet<VwAtencionAlPublico> VwAtencionAlPublicos { get; set; }

    public virtual DbSet<XC1> XC1s { get; set; }

    public virtual DbSet<XC2> XC2s { get; set; }

    public virtual DbSet<XC3> XC3s { get; set; }

    public virtual DbSet<XC4> XC4s { get; set; }

    public virtual DbSet<XDeterminativa> XDeterminativas { get; set; }

    public virtual DbSet<DenunciaContactoInicial> DenunciaContactoInicial { get; set; }

    public virtual DbSet<DenunciaEstadoTrabajador> DenunciaEstadoTrabajador { get; set; }

    public virtual DbSet<CertificadoCoberturaLog> CertificadosCoberturaLog { get; set; }


    public virtual DbSet<InteresPorMora> InteresesPorMora { get; set; }

    #endregion

    #region Configurations

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Modern_Spanish_CI_AS");

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<AfiTransferenciaDetalleDium>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AfiTransferenciaDetalleDia");

            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TotalFecha).HasColumnType("decimal(15, 2)");
        });

        modelBuilder.Entity<AfiTransferenciaTotalDium>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AfiTransferenciaTotalDia");

            entity.Property(e => e.TotalFecha).HasColumnType("decimal(15, 2)");
        });

        modelBuilder.Entity<AfiliadoCuentaCorriente>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AfiCta_PorInterno");

            entity.ToTable("AfiliadoCuentaCorriente");

            entity.Property(e => e.Art).HasColumnName("ART");
            entity.Property(e => e.Cuilsituacion).HasColumnName("CUILSituacion");
            entity.Property(e => e.Sac).HasColumnName("SAC");
        });
        
        modelBuilder.Entity<AfipArchivo>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("AfipArchivo");

            entity.Property(e => e.NombreArchivo)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.TipoArchivo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<AfipDeterminativa>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoAfipDeterminativa");

            entity.ToTable("AfipDeterminativa");

            entity.Property(e => e.Art).HasColumnName("ART");
            entity.Property(e => e.CodRectificativa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.Property(e => e.CuotaFijaVigente)
                .HasColumnType("decimal(9, 2)")
                .HasDefaultValue(0);

            entity.Property(e => e.AFIPArchivoDeterminativasInterno)
                .HasDefaultValue(0);
        });

        modelBuilder.Entity<AfipDeterminativaOr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AfipDeterminativaOR");

            entity.Property(e => e.Art).HasColumnName("ART");
            entity.Property(e => e.CodRectificativa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<AfipTransferencia>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoAfipTransferencias");

            entity.Property(e => e.Banco)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.CodSucursal)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.IndDbCr)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OrganismoDestino)
                .HasMaxLength(4)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AfipTransferenciasFecha>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AfiTransfFecha_PorInterno");

            entity.ToTable("AfipTransferenciasFecha");

            entity.Property(e => e.Cod312)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Com)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("COM");
            entity.Property(e => e.Gto)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("GTO");
            entity.Property(e => e.ImpGto).HasColumnName("ImpGTO");
            entity.Property(e => e.L51)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AfipTransferenciasFecha2>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInterno");

            entity.ToTable("AfipTransferenciasFecha2");

            entity.HasIndex(e => e.FechProc, "PorFecha");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.Cod312)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Com)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("COM");
            entity.Property(e => e.Gto)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("GTO");
            entity.Property(e => e.ImpGto).HasColumnName("ImpGTO");
            entity.Property(e => e.L51)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AfiprelacionesLaborale>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AFIPRelLab_PorInterno");

            entity.ToTable("AFIPRelacionesLaborales");

            entity.HasIndex(e => e.AfipArchivoInterno, "AFIPRelLab_PorAfipArchivoInterno");

            entity.Property(e => e.Registro).IsUnicode(false);
        });

        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AuditoriaArchivo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AudArc_PorInterno");

            entity.HasIndex(e => e.ArchivoNombre, "AudArc_PorArchivoNombre");

            entity.HasIndex(e => e.CampoPrimario, "AudArc_PorCampoPrimario");

            entity.HasIndex(e => e.EquipoNombre, "AudArc_PorEquipoNombre");

            entity.HasIndex(e => e.EventoFechaHora, "AudArc_PorEventoFechaHora");

            entity.HasIndex(e => e.ProcesoNombre, "AudArc_PorProcesoNombre");

            entity.HasIndex(e => e.UsuarioDocumento, "AudArc_PorUsuarioDocumento");

            entity.HasIndex(e => e.UsuarioInterno, "AudArc_PorUsuarioInterno");

            entity.HasIndex(e => e.UsuarioNombre, "AudArc_PorUsuarioNombre");

            entity.Property(e => e.ArchivoNombre)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.EquipoNombre)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ErrorCodigo)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.ErrorMensaje)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EventoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.ExeNombre)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.ExeVersion)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ProcesoNombre)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioNombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AuditoriaArchivosDetalle>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AudArcDet_PorInterno");

            entity.ToTable("AuditoriaArchivosDetalle");

            entity.HasIndex(e => e.AuditoriaArchivosInterno, "AudArcDet_PorAuditoriaArchivosInterno");

            entity.HasIndex(e => e.CampoNombre, "AudArcDet_PorCampoNombre");

            entity.Property(e => e.CampoNombre)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.CampoValor).IsUnicode(false);
        });

        modelBuilder.Entity<AuditoriaDetalle>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AudDet_PorInterno");

            entity.ToTable("AuditoriaDetalle");

            entity.HasIndex(e => new { e.AuditoriaInterno, e.Interno }, "AudDet_PorAuditoriaInterno");

            entity.Property(e => e.Blob).HasColumnType("image");
            entity.Property(e => e.Campo)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.Valor).HasColumnType("text");
        });

        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Aud_PorInterno");

            entity.HasIndex(e => new { e.Archivo, e.Interno }, "Aud_PorArchivo");

            entity.HasIndex(e => new { e.AutDocumentoInterno, e.Interno }, "Aud_PorAutDocumento");

            entity.HasIndex(e => new { e.FechaHora, e.Interno }, "Aud_PorFechaHora");

            entity.HasIndex(e => new { e.Proceso, e.Interno }, "Aud_PorProceso");

            entity.Property(e => e.Archivo)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.Equipo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ErrorMensaje)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.Proceso)
                .HasMaxLength(260)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AutDocumento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AutDoc_x_Interno");

            entity.ToTable("AutDocumento");

            entity.HasIndex(e => e.Documento, "AutDoc_x_Documento").IsUnique();

            entity.Property(e => e.Comentario)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AutDocumentoConexion>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AutDocCon_PorInterno");

            entity.ToTable("AutDocumentoConexion");

            entity.Property(e => e.AutDocumentoNombre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ConexionFechaHora).HasColumnType("datetime");
            entity.Property(e => e.ConexionTipo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DesconexionFechaHora).HasColumnType("datetime");
            entity.Property(e => e.DesconexionTipo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AutDocumentoSector>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AutDocSec_x_Interno");

            entity.ToTable("AutDocumentoSector");

            entity.HasIndex(e => new { e.InternoDocumento, e.InternoSector }, "AutDocSec_x_Documento_Sector");

            entity.HasIndex(e => e.Vigente, "AutDocSec_x_Vigente");
        });

        modelBuilder.Entity<AutDocumentoTarea>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AutDocTar_x_Interno");

            entity.ToTable("AutDocumentoTarea");

            entity.HasIndex(e => e.InternoDocumento, "AutDocTar_x_Documento");

            entity.HasIndex(e => new { e.InternoDocumento, e.InternoTarea }, "AutDocTar_x_Documento_Tarea").IsUnique();

            entity.HasIndex(e => new { e.InternoTarea, e.InternoDocumento }, "AutDocTar_x_Tarea_Documento").IsUnique();
        });

        modelBuilder.Entity<AutParametro>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoParametro");

            entity.ToTable("AutParametro");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<AutTarea>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AutTar_x_Interno");

            entity.ToTable("AutTarea");

            entity.HasIndex(e => e.Codigo, "AutTar_x_Codigo").IsUnique();

            entity.Property(e => e.Codigo)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        //modelBuilder.Entity<Aux>(entity =>
        //{
        //    entity
        //        .HasNoKey()
        //        .ToTable("Aux");

        //    entity.Property(e => e.Aux2)
        //        .HasMaxLength(100)
        //        .IsFixedLength();
        //});

        modelBuilder.Entity<AvisoObra>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("AviObr_PorInterno");

            entity.ToTable("AvisoObra", tb => tb.HasTrigger("AviObr_T_I_I_ObraNumero_ObraSecuencia"));

            entity.HasIndex(e => e.ConfirmacionFecha, "AviObr_PorConfirmacionFecha");

            entity.HasIndex(e => e.EmpleadorCuit, "AviObr_PorEmpleadorCUIT");

            entity.HasIndex(e => new { e.ObraNumero, e.ObraSecuencia }, "AviObr_PorObraNumero");

            entity.HasIndex(e => e.ObraTipo, "AviObr_PorObraTipo");

            entity.HasIndex(e => e.RecepcionFecha, "AviObr_PorRecepcionFecha");

            entity.Property(e => e.ActAlbanileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAltaMediaTension)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAscensores)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActDemolicion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActElectricidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActEstructMetalicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActExcavacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActHa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ActHA");
            entity.Property(e => e.ActInstalaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMayorMilSupCubierta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMediosIzaje)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMontajesElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActOtros)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ActPintura)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActSilletas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifComerciales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifOficinas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifPisosMultiples)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEscuelas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqHospitales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqUrbanizacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqViviendas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DireccionCalleRuta)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.DireccionCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("DireccionCPA");
            entity.Property(e => e.DireccionDeptoPartido)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionLocalidad)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionNumero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DuctosEstaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosTuberias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IngCivAeropuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAlcantarillas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAutopistas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCalles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCaminos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrFerroviarias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrHidraulicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuentes)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivTuneles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndDestileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndGenElectrica)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndManufUrbana)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndMineria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstExcavaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstAireAcon)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstHidrGas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstReparaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesComunicaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesTransElectAv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectAV");
            entity.Property(e => e.RedesTransElectBv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectBV");
        });

        modelBuilder.Entity<CantidadesAgrupadasCiiu>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CanAgrCIIU_PorInterno");

            entity.ToTable("CantidadesAgrupadasCIIU");

            entity.Property(e => e.Alta).HasColumnType("datetime");
            entity.Property(e => e.CantidadCuit).HasColumnName("CantidadCUIT");
            entity.Property(e => e.CantidadEstablecimientosGrupoPyMes).HasColumnName("CantidadEstablecimientosGrupoPyMEs");
            entity.Property(e => e.CantidadEstablecimientosRar).HasColumnName("CantidadEstablecimientosRAR");
            entity.Property(e => e.CantidadEstablecimientosRgrl).HasColumnName("CantidadEstablecimientosRGRL");
            entity.Property(e => e.Ciiu1).HasColumnName("CIIU1");
            entity.Property(e => e.Modificacion).HasColumnType("datetime");
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CantidadesEstablecimientosProvincium>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CanEstPro_PorInterno");

            entity.Property(e => e.Alta).HasColumnType("datetime");
            entity.Property(e => e.Modificacion).HasColumnType("datetime");
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CantidadesMontosPresupuestado>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CanMonPre_PorInterno");

            entity.Property(e => e.Alta).HasColumnType("datetime");
            entity.Property(e => e.Modificacion).HasColumnType("datetime");
            entity.Property(e => e.Observacion)
                .HasMaxLength(1000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Capacitacione>(entity =>
        {
            entity.HasKey(e => e.CapacitacionesId);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CapacitacionesEmpleador>(entity =>
        {
            entity.ToTable("CapacitacionesEmpleador");

            entity.Property(e => e.Cuitempleador).HasColumnName("CUITEmpleador");
            entity.Property(e => e.FechaAcredito).HasColumnType("datetime");
        });

        modelBuilder.Entity<CapacitacionesPregunta>(entity =>
        {
            entity.HasKey(e => e.CapacitacionesPreguntasId).HasName("PK_CapacitacionesCuestionarios");
        });

        modelBuilder.Entity<CapacitacionesUsuario>(entity =>
        {
            entity.HasKey(e => e.CapacitacionesUsuariosId);

            entity.Property(e => e.Calificacion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
        });

        modelBuilder.Entity<Ccmmcaso>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CCMMCas_PorInterno");

            entity.ToTable("CCMMCasos");

            entity.HasIndex(e => e.DenunciaInterno, "CCMMCas_PorDenunciaInterno");

            entity.HasIndex(e => e.Estado, "CCMMCas_PorEstado");

            entity.HasIndex(e => e.MotivoCodigo, "CCMMCas_PorMotivoCodigo");

            entity.HasIndex(e => e.NroCaso, "CCMMCas_PorNroCaso").IsUnique();

            entity.HasIndex(e => e.TipoCodigo, "CCMMCas_PorTipoCodigo");

            entity.Property(e => e.Expediente)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.HonLetrApellidoNombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HonLetrCuil).HasColumnName("HonLetrCUIL");
            entity.Property(e => e.HonLetrDomicilioElectronico)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HonLetrTelefono)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<CcmmcasosAdjunto>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CCMMCasAdj_PorInterno");

            entity.ToTable("CCMMCasosAdjuntos");

            entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasAdj_PorCCMMCasosInterno");

            entity.HasIndex(e => e.TipoInterno, "CCMMCasAdj_PorTipoInterno");

            entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CcmmcasosCaratulaExpediente>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CCMMCasCarExp_PorInterno");

            entity.ToTable("CCMMCasosCaratulaExpediente");

            entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasCarExp_PorCCMMCasosInterno");

            entity.HasIndex(e => e.EnvioFechaHora, "CCMMCasCarExp_PorEnvioFechaHora");

            entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
            entity.Property(e => e.EnvioCelular)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EnvioComisionMedica)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EnvioContingencia)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EnvioDomicilioDelDamnificado)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EnvioEmail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("EnvioEMail");
            entity.Property(e => e.EnvioFechaHora).HasColumnType("datetime");
            entity.Property(e => e.EnvioRelato)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EnvioTelefono)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RespuestaComisionMedica)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RespuestaDomicilio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RespuestaExpediente)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RespuestaFechaHora).HasColumnType("datetime");
            entity.Property(e => e.RespuestaNombreyApellidoDamnificado)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CcmmcasosTipoDeterminacionIncapacidad>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CCMMCasTipDetInc_PorInterno");

            entity.ToTable("CCMMCasosTipoDeterminacionIncapacidad");

            entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasTipDetInc_PorCCMMCasosInterno").IsUnique();

            entity.Property(e => e.AudHomoAccesoAudiencia)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoApelacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AudHomoApelacionAnteQuien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoApelacionQuienApela)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.AudHomoNoRealizadaMotivo)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoRealizadaApellidoNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoRealizadaCuil).HasColumnName("AudHomoRealizadaCUIL");
            entity.Property(e => e.AudHomoRealizadaDomicilioElectronico)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoRealizadaTelefono)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AudMediFechaHora).HasColumnType("datetime");
            entity.Property(e => e.AudMediPeritoMedicoApellido)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AudMediPeritoMedicoNombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
            entity.Property(e => e.DicMediCaracter)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DicMediContinuarPrestaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DicMediInterponerRecurso)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DicMediResuelveCmj)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DicMediResuelveCMJ");
        });

        modelBuilder.Entity<CcmmcasosTipoValoracionDanio>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("CCMMCasTipValDan_PorInterno");

            entity.ToTable("CCMMCasosTipoValoracionDanio");

            entity.HasIndex(e => e.CcmmcasosInterno, "CCMMCasTipValDan_PorCCMMCasosInterno").IsUnique();

            entity.Property(e => e.AcuHomoJuicioExpediente)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoAccesoAudiencia)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoApoderadoInterviniente)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AudHomoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.AudHomoHomologado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AudMediFechaHora).HasColumnType("datetime");
            entity.Property(e => e.CcmmcasosInterno).HasColumnName("CCMMCasosInterno");
            entity.Property(e => e.Ilp).HasColumnName("ILP");
            entity.Property(e => e.Ilp1).HasColumnName("ILP1");
            entity.Property(e => e.JunMediAcuerdo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.JunMediLetrado)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.JunMediObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Conciliadore>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Conc_PorInterno");

            entity.HasIndex(e => e.Codigo, "Conc_PorCodigo").IsUnique();

            entity.Property(e => e.Apellido)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Domicilio)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(120)
                .IsUnicode(false);
        });
        
        modelBuilder.Entity<CtaCtePago>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Concepto).HasMaxLength(50);
        });

        modelBuilder.Entity<CtaCteRetencione>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Concepto).HasMaxLength(50);
        });

        modelBuilder.Entity<CtaCteTiposPago>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("CtaCteTiposPago");

            entity.Property(e => e.Descripcion).HasMaxLength(50);
        });

        modelBuilder.Entity<CtaCteTiposRetencion>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("CtaCteTiposRetencion");

            entity.Property(e => e.Descripcion).HasMaxLength(50);
        });
        
        modelBuilder.Entity<DemandasJudiciale>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DemJud_PorInterno");

            entity.HasIndex(e => e.DenunciaInterno, "DemJud_PorDenunciaInterno");

            entity.Property(e => e.AccidentePrevio)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AltaProfMediacionPrevia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CasoDudoso)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CoberturaPmi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CoberturaPMI");
            entity.Property(e => e.DocumentacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.MediacionConciliada)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NotiSrtanexoArchivos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTAnexoArchivos");
            entity.Property(e => e.NotiSrtanexoArchivosFecha).HasColumnName("NotiSRTAnexoArchivosFecha");
            entity.Property(e => e.NotiSrtanexoArchivosPlazo).HasColumnName("NotiSRTAnexoArchivosPlazo");
            entity.Property(e => e.NotiSrtcambiaLetradoPerito)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCambiaLetradoPerito");
            entity.Property(e => e.NotiSrtcambiaLetradoPeritoFecha).HasColumnName("NotiSRTCambiaLetradoPeritoFecha");
            entity.Property(e => e.NotiSrtcambiaLetradoPeritoPlazo).HasColumnName("NotiSRTCambiaLetradoPeritoPlazo");
            entity.Property(e => e.NotiSrtcargaDatosSistema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCargaDatosSistema");
            entity.Property(e => e.NotiSrtcargaDatosSistemaFecha).HasColumnName("NotiSRTCargaDatosSistemaFecha");
            entity.Property(e => e.NotiSrtcargaDatosSistemaPlazo).HasColumnName("NotiSRTCargaDatosSistemaPlazo");
            entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientes)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCargaProfesionalesIntervinientes");
            entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesFecha).HasColumnName("NotiSRTCargaProfesionalesIntervinientesFecha");
            entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesPlazo).HasColumnName("NotiSRTCargaProfesionalesIntervinientesPlazo");
            entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferibles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCargarDatosObligatoriosDiferibles");
            entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesFecha).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesFecha");
            entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesPlazo).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesPlazo");
            entity.Property(e => e.NotiSrtinformarActuacionJudicial)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTInformarActuacionJudicial");
            entity.Property(e => e.NotiSrtinformarDictamen)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTInformarDictamen");
            entity.Property(e => e.NotiSrtinformarDictamenFecha).HasColumnName("NotiSRTInformarDictamenFecha");
            entity.Property(e => e.NotiSrtinformarDictamenPlazo).HasColumnName("NotiSRTInformarDictamenPlazo");
            entity.Property(e => e.RubricadoAsentarDatosSegunRaj).HasColumnName("RubricadoAsentarDatosSegunRAJ");
            entity.Property(e => e.RubricadoAsentarMediacionRaj).HasColumnName("RubricadoAsentarMediacionRAJ");
            entity.Property(e => e.SiniSinAltaRegistroMediacionRaj).HasColumnName("SiniSinAltaRegistroMediacionRAJ");
            entity.Property(e => e.SiniestroAlta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SiniestroRechazado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<DemandasJudicialesActuacionesJudiciale>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DemJudActJud_PorInterno");

            entity.HasIndex(e => e.DemandasJudicialesInterno, "DemJudActJud_PorDemandasJudicialesInterno");

            entity.Property(e => e.ActuacionArt)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ActuacionART");
            entity.Property(e => e.CaracterArt).HasColumnName("CaracterART");
            entity.Property(e => e.Caratula)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CertificadosMedicos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ContingenciaReclamada1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ContingenciaReclamada2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ContingenciaReclamada3)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CorteProvincialAjustaBaremo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CorteProvincialSentencia)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CorteSupremaAjustaBaremo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CorteSupremaSentencia)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DenunciaPenal)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DenunciaPenalDepartamentoJudicial)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.DenunciaPenalExpedienteNumero)
                .HasMaxLength(18)
                .IsUnicode(false);
            entity.Property(e => e.DepartamentoJudicial)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.EnfermedadReclamada1)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.EnfermedadReclamada2)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.EnfermedadReclamada3)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.EstudiosMedicos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ExamenFisicoArt)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ExamenFisicoART");
            entity.Property(e => e.ExpedienteNro)
                .HasMaxLength(18)
                .IsUnicode(false);
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.InstanciaPrimeraAjustaBaremo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.InstanciaPrimeraSentencia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.InstanciaSegundaAjustaBaremo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.InstanciaSegundaSentencia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LitigioTrazadorNumero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MontoReclamadoIndeterminado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObjetoReclamo1)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ObjetoReclamo2)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ObjetoReclamo3)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SecloNumeroMediacionPrevia)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
            entity.Property(e => e.VinculoLaboral)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<DemandasJudicialesActuacionesProfesionale>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DemActPro_PorInterno");

            entity.HasIndex(e => e.DemandasJudicialesInterno, "DemActPro_PorDemandasJudicialesInterno");

            entity.Property(e => e.DomicilioConstituido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EstudioJuridico)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExpedienteJudicialNumero)
                .HasMaxLength(18)
                .IsUnicode(false);
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ProfesionalApellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProfesionalCuit).HasColumnName("ProfesionalCUIT");
            entity.Property(e => e.ProfesionalId)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ProfesionalMatricula)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ProfesionalNombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProfesionalTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SecloNumeroMediacionPrevia)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<DemandasJudicialesConciliacion>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DemJudCon_PorInterno");

            entity.ToTable("DemandasJudicialesConciliacion");

            entity.HasIndex(e => e.DemandasJudicialesInterno, "DemJudCon_PorDemandasJudicialesInterno");

            entity.Property(e => e.Caratula)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ConciliacionEstado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ConciliacionInstanciaExpedienteNumero)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ConciliacionServicio)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ConciliadorApellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConciliadorCodigo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.ConciliadorNombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ContingenciaReclamada1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ContingenciaReclamada2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ContingenciaReclamada3)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CuilDni).HasColumnName("CuilDNI");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.MinisterioSecretariaCodigo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ReclamadoMontoIndeterminado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SinSiniestro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<DenunciaInstanciaAuditorium>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DenInstAud_PorInterno");

            entity.Property(e => e.AuditorNombre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.AutorizacionEstado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<DenunciaInstanciaImagen>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.ArchivoNombre)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Imagen).HasColumnType("image");
        });

        modelBuilder.Entity<DenunciaInstanciaReingreso>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DenInstRg_PorInterno");

            entity.ToTable("DenunciaInstanciaReingreso");

            entity.HasIndex(e => e.DenInstInterno, "DenInstRg_PorDenInst_Interno");

            entity.Property(e => e.DenInstInterno).HasColumnName("DenInst_Interno");
            entity.Property(e => e.MotivoAltaFechaHora).HasColumnType("datetime");
            entity.Property(e => e.MotivoDenegacion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MotivoIndicaciones)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DenunciaInstanciaReintegro>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DenInstRt_PorInterno");

            entity.ToTable("DenunciaInstanciaReintegro");

            entity.HasIndex(e => e.DenInstInterno, "DenInstRt_PorDenInst_Interno");

            entity.Property(e => e.Beneficiario)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DenInstInterno).HasColumnName("DenInst_Interno");
            entity.Property(e => e.NroCuenta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SolicitanteCuit).HasColumnName("SolicitanteCUIT");
            entity.Property(e => e.TipoDeCuenta)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Totales).HasColumnType("decimal(14, 2)");
        });

        modelBuilder.Entity<DenunciaInstanciaReintegroDetalle>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("DenInstRtDet_PorInterno");

            entity.ToTable("DenunciaInstanciaReintegroDetalle");

            entity.HasIndex(e => new { e.DenInstRtInterno, e.Secuencia }, "DenInstRtDet_PorDenInstRt_Interno").IsUnique();

            entity.HasIndex(e => e.DenInstInterno, "DenInstRtDet_PorDenInst_Interno");

            entity.Property(e => e.DenInstInterno).HasColumnName("DenInst_Interno");
            entity.Property(e => e.DenInstRtInterno).HasColumnName("DenInstRt_Interno");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Factura)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Monto).HasColumnType("decimal(14, 2)");
        });

        modelBuilder.Entity<DenunciaInstancia>(entity =>
        {
            
        });

        modelBuilder.Entity<DenunciaSiniestroPractica>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoSiniestroPractica");

            entity.ToTable("DenunciaSiniestroPractica");

            entity.Property(e => e.AutorizacionComentario)
                .HasMaxLength(101)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(101)
                .IsFixedLength();
            entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
        });

        modelBuilder.Entity<DinerariaCabecera>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoDinerariaCabecera");

            entity.ToTable("DinerariaCabecera");

            entity.HasIndex(e => e.SiniestroNumero, "PorSiniestroNumero");

            entity.Property(e => e.CodigoSrt).HasColumnName("CodigoSRT");
            entity.Property(e => e.SiniestroTipo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<DinerariaNovedad>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoDinerariaNovedad");

            entity.ToTable("DinerariaNovedad");

            entity.HasIndex(e => e.DinerariaCabeceraInterno, "PorDinerariaCabeceraInterno");

            entity.Property(e => e.BajaMotivo)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.ExpedienteNumero)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.FechaPedidoDocumentacionDh).HasColumnName("FechaPedidoDocumentacionDH");
            entity.Property(e => e.IncapacidadGrado)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.IncapacidadPorcentaje).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.IncapacidadPreexistente).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MontoAdicional).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoAjustes).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoCapital).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoCompensacion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoIntereses).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.OrganismoInterviniente)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.TipoPrestacion)
                .HasMaxLength(20)
                .IsFixedLength();
            entity.Property(e => e.TipoResponsabilidad)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<EmpleadorCuentaCorriente>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoEmpleadorCuentaCorriente");

            entity.ToTable("EmpleadorCuentaCorriente");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DeterminativaAtransferir).HasColumnName("DeterminativaATransferir");
            entity.Property(e => e.DeterminativaTotRemImpo).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Sac).HasColumnName("SAC");
            entity.Property(e => e.TransferenciaImporte).HasColumnType("decimal(14, 2)");
        });

        modelBuilder.Entity<EmpleadorCuentaCorriente2>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoEmpleadorCuentaCorriente2");

            entity.ToTable("EmpleadorCuentaCorriente2");

            entity.Property(e => e.Adicionales).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DeterminativaAlicuota).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeterminativaCuotaFija).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeterminativaPagoTotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeterminativaTotRemImpo).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.DiasTrabajados).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.HsExtras).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.NoRemunerativo).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Premios).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.RemImporte).HasColumnType("decimal(14, 4)");
            entity.Property(e => e.RemuneracionR).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.RemuneracionTotal).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.Sac)
                .HasColumnType("decimal(14, 4)")
                .HasColumnName("SAC");
            entity.Property(e => e.Sueldo).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.TransferenciaImporte).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.VacacionesAdelanto).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.ZonaDesfavorable).HasColumnType("decimal(14, 2)");
        });

        modelBuilder.Entity<EmpleadorCuentaCorrienteCompletum>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("EmpCtaCom_PorInterno");

            entity.HasIndex(e => new { e.Cuit, e.Periodo, e.ObligacionSecuencia }, "EmpCtaCom_PorCuitPeriodo").IsUnique();

            entity.HasIndex(e => e.IdArchivo, "EmpCtaCom_PorIdArchivo");

            entity.HasIndex(e => e.PresuntaInterno, "EmpCtaCom_PorPresuntaInterno");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Sac).HasColumnName("SAC");
        });

        modelBuilder.Entity<EmpleadorCuentaCorrientePresuntum>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("EmpCtaPres_PorInterno");

            entity.HasIndex(e => new { e.Cuit, e.Periodo }, "EmpCtaPres_PorCUITPeriodo").IsUnique();

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DeterminativaAtransferir).HasColumnName("DeterminativaATransferir");
            entity.Property(e => e.Sac).HasColumnName("SAC");
        });

        modelBuilder.Entity<EnfermedadReclamadum>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("EnfRec_PorInterno");

            entity.HasIndex(e => e.Codigo, "EnfRec_PorCodigo").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ExamenesPeriodico>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("ExaPer_PorInterno");

            entity.HasIndex(e => e.FormulariosRarinterno, "ExaPer_PorFormulariosRARInterno");

            entity.HasIndex(e => e.RefPrestadorInterno, "ExaPer_PorRefPrestadorInterno");

            entity.Property(e => e.Creacion).HasColumnType("datetime");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.FormulariosRarinterno).HasColumnName("FormulariosRARInterno");
        });

        modelBuilder.Entity<ExamenesPeriodicosTrabajadore>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("ExaPerTra_PorInterno");

            entity.HasIndex(e => e.AgenteCodigo, "ExaPerTra_PorAgenteCodigo");

            entity.HasIndex(e => e.ExamenesPeriodicosInterno, "ExaPerTra_PorExamenesPeriodicosInterno");

            entity.HasIndex(e => e.Operador, "ExaPerTra_PorOperador");

            entity.Property(e => e.Accion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.Finalizacion).HasColumnType("datetime");
            entity.Property(e => e.Ingreso).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1023)
                .IsUnicode(false);
            entity.Property(e => e.Sector)
                .HasMaxLength(127)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ExamenesPeriodicosTrabajadoresAdjunto>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("ExaPerTraAdj_PorInterno");

            entity.HasIndex(e => e.ExamenesPeriodicosInterno, "ExaPerTraAdj_PorExamenesPeriodicosInterno");

            entity.HasIndex(e => e.ExamenesPeriodicosTrabajadoresInterno, "ExaPerTraAdj_PorExamenesPeriodicosTrabajadoresInterno");

            entity.Property(e => e.Adjunto)
                .HasMaxLength(260)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ExamenesPeriodicosTrabajadoresExamene>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("ExaPerTraExa_PorInterno");

            entity.HasIndex(e => e.ExamenesPeriodicosInterno, "ExaPerTraExa_PorExamenesPeriodicosInterno");

            entity.HasIndex(e => e.ExamenesPeriodicosTrabajadoresInterno, "ExaPerTraExa_PorExamenesPeriodicosTrabajadoresInterno");

            entity.HasIndex(e => e.RefExamenesPeriodicosTiposInterno, "ExaPerTraExa_PorRefExamenesPeriodicosTiposInterno");

            entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.Realizacion).HasColumnType("datetime");
            entity.Property(e => e.Resultado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Formularios2>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("Formularios2");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });        

        modelBuilder.Entity<GestionCabecera>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoGestionCabecera");

            entity.ToTable("GestionCabecera");

            entity.HasIndex(e => new { e.IdCotizacion, e.Interno }, "GesCab_x_IdCotizacion").IsUnique();

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdCotizacion).HasDefaultValue(0);
            entity.Property(e => e.Origen)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TipoOperacion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GestionMovimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoGestionMovimientos");

            entity.ToTable("GestionMovimiento");

            entity.Property(e => e.Caracteristica)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GestionMovimientoImagen>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoGestionMovimientoImagen");

            entity.ToTable("GestionMovimientoImagen");

            entity.Property(e => e.ArchivoNombre)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.Imagen).HasColumnType("image");
            entity.Property(e => e.Referencia)
                .HasMaxLength(500)
                .IsFixedLength();
        });

        modelBuilder.Entity<GregarTrabajadore>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Comentario)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.DocTipo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InteresesEmpleadoresVencimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("IntEmpVen_PorInterno");

            entity.HasIndex(e => e.Periodo, "IntEmpVen_PorPeriodo").IsUnique();

            entity.HasIndex(e => e.Vencimiento0a3, "IntEmpVen_PorVencimiento0a3");
        });

        modelBuilder.Entity<InvestigacionAt>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("InvAT_PorInterno");

            entity.ToTable("InvestigacionAT");

            entity.HasIndex(e => e.DenunciaInterno, "InvAT_PorDenunciaInterno");

            entity.HasIndex(e => e.Estado, "InvAT_PorEstado");

            entity.HasIndex(e => e.SiniestroNumero, "InvAT_PorSiniestroNumero");

            entity.Property(e => e.AccDatAgenteCausante)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.AccDatDescripcion)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.AccDatFechaHora).HasColumnType("datetime");
            entity.Property(e => e.AccDatHechosNecesarios)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.AccDatTareasHabituales)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.AccDatTareasRealizaba)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.EmplCiiu).HasColumnName("EmplCIIU");
            entity.Property(e => e.EmplCiudad)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.EmplCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("EmplCPA");
            entity.Property(e => e.EmplCuit).HasColumnName("EmplCUIT");
            entity.Property(e => e.EmplDomicilioCalleNumero)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.EmplGrupoFiscalizacionCodigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EmplGrupoFiscalizacionDescripcion)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.EmplProvinciaDgi).HasColumnName("EmplProvinciaDGI");
            entity.Property(e => e.EmplProvinciaNombre)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.EmplRazonSocial)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EmplTelefono)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.Mayor100Km)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.OcurCiiu).HasColumnName("OcurCIIU");
            entity.Property(e => e.OcurCiudad)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.OcurCodLocalidadSrt)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("OcurCodLocalidadSRT");
            entity.Property(e => e.OcurCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("OcurCPA");
            entity.Property(e => e.OcurCuit).HasColumnName("OcurCUIT");
            entity.Property(e => e.OcurDomicilioCalle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OcurDomicilioDpto)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OcurDomicilioPiso)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.OcurEstabTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OcurGrupoFiscalizacionCodigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OcurGrupoFiscalizacionDescripcion)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.OcurLugarDescripcion)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.OcurOtrosDatos)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.OcurPartido)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.OcurProvinciaDgi).HasColumnName("OcurProvinciaDGI");
            entity.Property(e => e.OcurProvinciaNombre)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.OcurRazonSocial)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.OcurTelefono)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.RespApeNom)
                .HasMaxLength(35)
                .IsUnicode(false);
            entity.Property(e => e.RespColegio)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.RespMatriculaNumero)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.RespMatriculaRuguNumero)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.RespMatriculaRuthNumero)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.RespTitulo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Roamanio).HasColumnName("ROAMAnio");
            entity.Property(e => e.Roamnumero).HasColumnName("ROAMNumero");
            entity.Property(e => e.TrabApeNom)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TrabCiudad)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.TrabCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("TrabCPA");
            entity.Property(e => e.TrabCuil).HasColumnName("TrabCUIL");
            entity.Property(e => e.TrabDomicilioCalleNumero)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.TrabNacionalidadDescripcion)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.TrabProvinciaDgi).HasColumnName("TrabProvinciaDGI");
            entity.Property(e => e.TrabProvinciaNombre)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.TrabPuestoActualAntiguedadUnidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TrabPuestoActualCiuo88).HasColumnName("TrabPuestoActualCIUO88");
            entity.Property(e => e.TrabPuestoActualDescripcion)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.TrabSexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TrabTelefono)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<InvestigacionAtcausa>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("InvATCau_PorInterno");

            entity.ToTable("InvestigacionATCausas");

            entity.HasIndex(e => e.InvestigacionAtinterno, "InvATCau_PorInvestigacionATInterno");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(7900)
                .IsUnicode(false);
            entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
        });

        modelBuilder.Entity<InvestigacionAtcomplementario>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("InvATCom_PorInterno");

            entity.ToTable("InvestigacionATComplementarios");

            entity.HasIndex(e => e.InvestigacionAtinterno, "InvATCom_PorInvestigacionATInterno");

            entity.Property(e => e.ApeNom)
                .HasMaxLength(35)
                .IsUnicode(false);
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
            entity.Property(e => e.LesionTipo)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Roamanio).HasColumnName("ROAMAnio");
            entity.Property(e => e.Roamnumero).HasColumnName("ROAMNumero");
        });

        modelBuilder.Entity<InvestigacionAtentrevista>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("InvATEnt_PorInterno");

            entity.ToTable("InvestigacionATEntrevistas");

            entity.HasIndex(e => e.InvestigacionAtinterno, "InvATEnt_PorInvestigacionATInterno");

            entity.Property(e => e.ApeNom)
                .HasMaxLength(35)
                .IsUnicode(false);
            entity.Property(e => e.Cargo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<InvestigacionAtmedida>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("InvATMed_PorInterno");

            entity.ToTable("InvestigacionATMedidas");

            entity.HasIndex(e => e.InvestigacionAtcausasInterno, "InvATMed_PorInvestigacionATCausasInterno");

            entity.HasIndex(e => e.InvestigacionAtinterno, "InvATMed_PorInvestigacionATInterno");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(7900)
                .IsUnicode(false);
            entity.Property(e => e.InvestigacionAtcausasInterno).HasColumnName("InvestigacionATCausasInterno");
            entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
        });

        modelBuilder.Entity<InvestigacionAtsegimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("InvATSeg_PorInterno");

            entity.ToTable("InvestigacionATSegimientos");

            entity.HasIndex(e => e.InvestigacionAtinterno, "InvATSeg_PorInvestigacionATInterno");

            entity.HasIndex(e => e.InvestigacionAtmedidasInterno, "InvATSeg_PorInvestigacionATMedidasInterno");

            entity.Property(e => e.InvestigacionAtinterno).HasColumnName("InvestigacionATInterno");
            entity.Property(e => e.InvestigacionAtmedidasInterno).HasColumnName("InvestigacionATMedidasInterno");
        });

        modelBuilder.Entity<Juzgado>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Juz_PorInterno");

            entity.HasIndex(e => e.Codigo, "Juz_PorCodigo").IsUnique();

            entity.Property(e => e.Circunscripcion)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Fuero)
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Modulo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Mod_PorInterno");

            entity.HasIndex(e => e.SistemaInterno, "Mod_PorSistemaInterno");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Notificacion>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Not_PorInterno");

            entity.HasIndex(e => e.ModuloInterno, "Not_PorModuloInterno");

            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObjetoReclamo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("ObjRec_PorInterno");

            entity.ToTable("ObjetoReclamo");

            entity.HasIndex(e => e.Codigo, "ObjRec_PorCodigo").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Pesecaratula>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESECar_PorInterno");

            entity.ToTable("PESECaratula");

            entity.HasIndex(e => e.EmpleadorCuit, "PESECar_PorEmpleadorCUIT");

            entity.HasIndex(e => e.EmpleadorPolizaNumero, "PESECar_PorEmpleadorPolizaNumero");

            entity.HasIndex(e => e.MuestraNumero, "PESECar_PorMuestraNumero");

            entity.Property(e => e.AlertaIgeempleador).HasColumnName("AlertaIGEEmpleador");
            entity.Property(e => e.AlertaIgesrt).HasColumnName("AlertaIGESRT");
            entity.Property(e => e.AlertaNotificacionSrt).HasColumnName("AlertaNotificacionSRT");
            entity.Property(e => e.AlertaPrs).HasColumnName("AlertaPRS");
            entity.Property(e => e.AlertaPrssrt).HasColumnName("AlertaPRSSRT");
            entity.Property(e => e.EmpleadorCorreo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmpleadorTelefono)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExclusionObservaciones)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.NotificacionMuestraSrt).HasColumnName("NotificacionMuestraSRT");
        });

        modelBuilder.Entity<PesedenunciasIncumplimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESEDenInc_PorInterno");

            entity.ToTable("PESEDenunciasIncumplimientos");

            entity.HasIndex(e => e.ContratoNumero, "PESEDenInc_PorContratoNumero");

            entity.HasIndex(e => e.DenunciaMotivoCodigo, "PESEDenInc_PorDenunciaMotivoCodigo");

            entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEDenInc_PorEstablecimientoEmpresaCodigo");

            entity.HasIndex(e => e.NotificacionArtfecha, "PESEDenInc_PorNotificacionARTFecha");

            entity.HasIndex(e => e.PesecaratulaInterno, "PESEDenInc_PorPESECaratulaInterno");

            entity.HasIndex(e => e.RegularizacionFecha, "PESEDenInc_PorRegularizacionFecha");

            entity.HasIndex(e => e.VerificacionFecha, "PESEDenInc_PorVerificacionFecha");

            entity.Property(e => e.DenunciaMotivoCodigo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.NotificacionArtfecha).HasColumnName("NotificacionARTFecha");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
        });

        modelBuilder.Entity<Peseigeestablecimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESEIGEEst_PorInterno");

            entity.ToTable("PESEIGEEstablecimiento");

            entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEIGEEst_PorEstablecimientoEmpresaCodigo");

            entity.HasIndex(e => e.PesecaratulaInterno, "PESEIGEEst_PorPESECaratulaInterno");

            entity.HasIndex(e => e.Peseigeinterno, "PESEIGEEst_PorPESEIGEInterno");

            entity.Property(e => e.At10diasMenos).HasColumnName("AT10DiasMenos");
            entity.Property(e => e.At11diasMas).HasColumnName("AT11DiasMas");
            entity.Property(e => e.AtsecuelasIncapacitantes).HasColumnName("ATSecuelasIncapacitantes");
            entity.Property(e => e.Eptotal).HasColumnName("EPTotal");
            entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
            entity.Property(e => e.Peseigeinterno).HasColumnName("PESEIGEInterno");
        });

        modelBuilder.Entity<PeseinformeGeneralEmpleador>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESEIGE_PorInterno");

            entity.ToTable("PESEInformeGeneralEmpleador");

            entity.HasIndex(e => e.PesecaratulaInterno, "PESEIGE_PorPESECaratulaInterno");

            entity.HasIndex(e => e.Igeestado, "PESEIGE_PorPESEIGEEstado");

            entity.HasIndex(e => e.Igenumero, "PESEIGE_PorPESEIGENumero");

            entity.HasIndex(e => e.MuestraNumero, "PESEIGE_PorPESEMuestraNumero");

            entity.HasIndex(e => e.MuestraPeriodoDesde, "PESEIGE_PorPESEMuestraPeriodoDesde");

            entity.Property(e => e.Igeestado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("IGEEstado");
            entity.Property(e => e.Igenumero).HasColumnName("IGENumero");
            entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
        });

        modelBuilder.Entity<PeseplanReduccionSiniestralidad>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESEPRS_PorInterno");

            entity.ToTable("PESEPlanReduccionSiniestralidad");

            entity.HasIndex(e => e.AgenteMaterialCausante, "PESEPRS_PorAgenteMaterialCausante");

            entity.HasIndex(e => e.EmpleadorFechaComprometida, "PESEPRS_PorEmpleadorFechaComprometida");

            entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEPRS_PorEstablecimientoEmpresaCodigo");

            entity.HasIndex(e => e.FormaOcurrenciaDiagnostico, "PESEPRS_PorFormaOcurrenciaDiagnostico");

            entity.HasIndex(e => e.MedidaPreventivaClasificacion, "PESEPRS_PorMedidaPreventivaClasificacion");

            entity.HasIndex(e => e.MedidaPreventivaNumero, "PESEPRS_PorMedidaPreventivaNumero");

            entity.HasIndex(e => e.PesecaratulaInterno, "PESEPRS_PorPESECaratulaInterno");

            entity.HasIndex(e => e.Prsnumero, "PESEPRS_PorPRSNumero");

            entity.HasIndex(e => e.PrssuscripcionFecha, "PESEPRS_PorPRSSuscripcionFecha");

            entity.HasIndex(e => e.Prstipo, "PESEPRS_PorPRSTipo");

            entity.HasIndex(e => e.VerificacionArtfecha, "PESEPRS_PorVerificacionARTFecha");

            entity.Property(e => e.MedidaPreventivaDescripcion)
                .HasMaxLength(1500)
                .IsUnicode(false);
            entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
            entity.Property(e => e.Prsnumero).HasColumnName("PRSNumero");
            entity.Property(e => e.PrssuscripcionFecha).HasColumnName("PRSSuscripcionFecha");
            entity.Property(e => e.Prstipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRSTipo");
            entity.Property(e => e.VerificacionArtfecha).HasColumnName("VerificacionARTFecha");
        });

        modelBuilder.Entity<PeseplanVisita>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESEPlaVis_PorInterno");

            entity.ToTable("PESEPlanVisitas");

            entity.HasIndex(e => e.ContratoNumero, "PESEPlaVis_PorContratoNumero");

            entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESEPlaVis_PorEstablecimientoEmpresaCodigo");

            entity.HasIndex(e => e.MedidaPreventivaNumero, "PESEPlaVis_PorMedidaPreventivaNumero");

            entity.HasIndex(e => e.PesecaratulaInterno, "PESEPlaVis_PorPESECaratulaInterno");

            entity.HasIndex(e => e.VisitaFecha, "PESEPlaVis_PorVisitaFecha");

            entity.HasIndex(e => e.VisitaMotivo, "PESEPlaVis_PorVisitaMotivo");

            entity.HasIndex(e => e.VisitaNumero, "PESEPlaVis_PorVisitaNumero");

            entity.HasIndex(e => e.VisitaResultado, "PESEPlaVis_PorVisitaResultado");

            entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
        });

        modelBuilder.Entity<PeseseguimientoPr>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PESESegPRS_PorInterno");

            entity.ToTable("PESESeguimientoPRS");

            entity.HasIndex(e => e.EstablecimientoEmpresaCodigo, "PESESegPRS_PorEstablecimientoEmpresaCodigo");

            entity.HasIndex(e => e.MedidaPreventivaCumplimiento, "PESESegPRS_PorMedidaPreventivaCumplimiento");

            entity.HasIndex(e => e.MedidaPreventivaNumero, "PESESegPRS_PorMedidaPreventivaNumero");

            entity.HasIndex(e => e.PesecaratulaInterno, "PESESegPRS_PorPESECaratulaInterno");

            entity.HasIndex(e => e.VerificacionArtfecha, "PESESegPRS_PorVerificacionARTFecha");

            entity.Property(e => e.MedidaPreventivaCumplimiento)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PesecaratulaInterno).HasColumnName("PESECaratulaInterno");
            entity.Property(e => e.VerificacionArtfecha).HasColumnName("VerificacionARTFecha");
        });

        modelBuilder.Entity<PolizaCabecera>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoPolizaCabecera");

            entity.ToTable("PolizaCabecera");

            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.PolizaEstado)
                .HasMaxLength(20)
                .IsFixedLength();
            entity.Property(e => e.PolizaSpd).HasColumnName("PolizaSPD");
        });

        modelBuilder.Entity<PolizaDato>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorPolizaInterno");

            entity.Property(e => e.Ciiu).HasColumnName("CIIU");
            entity.Property(e => e.ClausulaPenal)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EmpleadorIlt)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("EmpleadorILT");
            entity.Property(e => e.EsPrestador)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.FirmanteCuil).HasColumnName("FirmanteCUIL");
            entity.Property(e => e.FirmanteCuit).HasColumnName("FirmanteCUIT");
            entity.Property(e => e.FirmanteNombre)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.FirmanteRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.NivelCumplimiento)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.OrganizadorCuit).HasColumnName("OrganizadorCUIT");
            entity.Property(e => e.OrganizadorRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.PromotorCuit).HasColumnName("PromotorCUIT");
            entity.Property(e => e.PromotorRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Spdestado)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("SPDEstado");
        });

        modelBuilder.Entity<PosiblesVisita>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PosVis_PorInterno");

            entity.Property(e => e.AsignadaFecha).HasColumnType("datetime");
            entity.Property(e => e.Cuitempresa).HasColumnName("CUITEmpresa");
            entity.Property(e => e.CumplimientoItem)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DesdeFecha).HasColumnType("datetime");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoFecha).HasColumnType("datetime");
            entity.Property(e => e.FormOriginalFecha).HasColumnType("datetime");
            entity.Property(e => e.HastaFecha).HasColumnType("datetime");
            entity.Property(e => e.InformeFecha).HasColumnType("datetime");
            entity.Property(e => e.InformeIncumplimientoItemEstado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.InformeIncumplimientoItemFecha).HasColumnType("datetime");
            entity.Property(e => e.InformeNoRealizadaEstado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.InformeNoRealizadaFecha).HasColumnType("datetime");
            entity.Property(e => e.InfromeEstado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Origen)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RealizadaFecha).HasColumnType("datetime");
            entity.Property(e => e.RegularizEmplFecha).HasColumnType("datetime");
        });

        modelBuilder.Entity<Pregunta>(entity =>
        {
            entity.HasKey(e => e.PreguntasId);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Respuesta)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
        });        

        modelBuilder.Entity<Presentacion>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Present_PorInterno");

            entity.Property(e => e.CUIT).HasColumnName("CUIT");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.FechaHoraGeneracion).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ProvCajaMovimiento>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvCajaMovimiento");

            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ReferenteDatosCuit).HasColumnName("ReferenteDatosCUIT");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ProvCajaProceso>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvCajaProceso");

            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ProvCajaProcesoPago>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvCajaProcesoPago");

            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProvComprobante>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvComprobante");

            entity.Property(e => e.Cae).HasColumnName("CAE");
            entity.Property(e => e.CaevencimientoFecha).HasColumnName("CAEVencimientoFecha");
            entity.Property(e => e.CodigoAfip).HasColumnName("CodigoAFIP");
            entity.Property(e => e.EsMiPyMe).HasColumnName("EsMiPyME");
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Letra)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ProvComprobanteDetalle>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvComprobanteDetalle");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ImporteIva).HasColumnName("ImporteIVA");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProvComprobatePorProvOrdenPago>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvComprobatePorProvOrdenPago");

            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProvCtaCteEntidadFinanciera>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvCtaCteEntidadFinanciera");

            entity.Property(e => e.Cbu)
                .HasMaxLength(22)
                .IsUnicode(false)
                .HasColumnName("CBU");
            entity.Property(e => e.DestinoTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OrigenTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ProvCtaCteProveedor>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvCtaCteProveedor");
        });

        modelBuilder.Entity<ProvOrdenPago>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvOrdenPago");

            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProvOrdenPagoDetalle>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProvOrdenPagoDetalle");

            entity.Property(e => e.Numero)
                .HasMaxLength(22)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProvRetencione>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProveedorCuentaCorriente>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ProveedorCuentaCorriente");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Imagen).HasColumnType("image");
            entity.Property(e => e.Letra)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TipoMov)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ReclamoConsultaContacto>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ReclamoConsultaContacto");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ReclamoConsultaContactoDomicilio>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ReclamoConsultaContactoDomicilio");

            entity.Property(e => e.Direccion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ReclamoConsultaDetalle>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ReclamoConsultaDetalle", tb =>
                {
                    tb.HasTrigger("NotificacionAlUsuario");
                    tb.HasTrigger("email");
                });

            entity.Property(e => e.Asunto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Cuerpo)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.CuerpoHtml)
                .HasMaxLength(6000)
                .IsUnicode(false);
            entity.Property(e => e.Ingreso).HasColumnType("datetime");
            entity.Property(e => e.Movimiento)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Revision).HasColumnType("datetime");
        });

        modelBuilder.Entity<ReclamoConsultaMedio>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ReclamoConsultaMedio");

            entity.Property(e => e.Direccion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<ReclamoConsultaResponder>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("ReclamoConsultaResponder");
        });

        modelBuilder.Entity<ReclamoConsultum>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Apertura).HasColumnType("datetime");
            entity.Property(e => e.Cierre).HasColumnType("datetime");
        });
    
        modelBuilder.Entity<RefAgenteMaterialAsociado>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefAgenteMaterialAsociado");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.AgenteMaterialAsociado)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCcmmadjuntosTipo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefCCMMAdjTip_PorInterno");

            entity.ToTable("RefCCMMAdjuntosTipos");

            entity.HasIndex(e => new { e.MotivoCodigo, e.MotivoSecuencia }, "RefCCMMAdjTip_PorMotivoCodigo").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCcmmmotivo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefCCMMMot_PorInterno");

            entity.ToTable("RefCCMMMotivos");

            entity.HasIndex(e => e.Codigo, "RefCCMMMot_PorCodigo").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCcmmtipo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefCCMMTip_PorInterno");

            entity.ToTable("RefCCMMTipos");

            entity.HasIndex(e => e.Codigo, "RefCCMMTip_PorCodigo").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCiiu>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoRefCIIU");

            entity.ToTable("RefCIIU");

            entity.HasIndex(e => e.Ciiurev2, "PorCIIURev2");

            entity.HasIndex(e => e.CiiuRev4, "PorCIIURev4");

            entity.Property(e => e.Ciiurev2).HasColumnName("CIIURev2");
            entity.Property(e => e.DescripcionEquivalencia4).HasMaxLength(1000);
            entity.Property(e => e.DescripcionRev2)
                .HasMaxLength(128)
                .IsUnicode(false);
            entity.Property(e => e.DescripcionRev4)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCiiu2>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefCIIU2_PorInterno");

            entity.ToTable("RefCIIU2");

            entity.HasIndex(e => e.Codigo, "RefCIIU2_PorCodigo").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCiiu4>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefCIIU4");

            entity.Property(e => e.Interno).HasColumnName("CiiuRev4").ValueGeneratedNever();
            entity.Property(e => e.Descripcion2)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion4)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCiiuunDigito>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefCIIU1D_Por_Interno");

            entity.ToTable("RefCIIUUnDigito");

            entity.Property(e => e.Interno).ValueGeneratedOnAdd();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefContratosTipo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefConTip_PorInterno");

            entity.HasIndex(e => e.Codigo, "RefConTip_PorCodigo");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefCronogramaVisita>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefCroVis_PorInterno");

            entity.Property(e => e.Ciiuv3).HasColumnName("CIIUv3");
        });

        modelBuilder.Entity<RefDenunciaImagenTipo>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefDenunciaImagenTipo");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefDenunciaNotificacionTipo>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefDenunciaNotificacionTipo");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefDepartamento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoRefDepartamento");

            entity.ToTable("RefDepartamento");

            entity.HasIndex(e => e.Codigo, "PorCodigoDepartamento");

            entity.Property(e => e.Categoria)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Denominacion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ProvinciaCodigo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProvinciaNombre)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefDiagnostico>(entity =>
        {
            entity.HasKey(e => e.Cie10);

            entity.ToTable("RefDiagnostico");

            entity.Property(e => e.Cie10)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CIE10");
            entity.Property(e => e.Diagnostico)
                .HasMaxLength(100)
                .IsUnicode(false);
        });



        modelBuilder.Entity<RefEmpleadorRegimene>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefEmpReg_PorInterno");

            entity.HasIndex(e => e.Cuit, "RefEmpReg_PorCUIT");

            entity.HasIndex(e => e.TipoRegimen, "RefEmpReg_PorTipoRegimen");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.TipoRegimen)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefEspecialidad>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefEsp_x_Interno");

            entity.ToTable("RefEspecialidad");

            entity.HasIndex(e => e.Especialidad, "RefEsp_x_Especialidad");

            entity.Property(e => e.Especialidad)
                .HasMaxLength(64)
                .IsUnicode(false);
        });
        
        modelBuilder.Entity<RefEstadoCivil>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("RefEstadoCivil");

            entity.Property(e => e.Codigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefEvolucionFfep>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefEFFEP_PorInterno");

            entity.ToTable("RefEvolucionFFEP");

            entity.Property(e => e.Observaciones)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.Regimen)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefExamenesPeriodicosTipo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefExaPerTip_PorInterno");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(127)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefInvAtagenteCausante>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefInvATAgeCau_PorInterno");

            entity.ToTable("RefInvATAgenteCausante");

            entity.HasIndex(e => e.Codigo, "RefInvATAgeCau_PorCodigo");

            entity.HasIndex(e => e.Descripcion, "RefInvATAgeCau_PorDescripcion");

            entity.Property(e => e.Codigo)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefInvAtformaAccidente>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefInvATForAcc_PorInterno");

            entity.ToTable("RefInvATFormaAccidente");

            entity.HasIndex(e => e.Codigo, "RefInvATForAcc_PorCodigo");

            entity.HasIndex(e => e.Descripcion, "RefInvATForAcc_PorDescripcion");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefInvAtnaturalezaLesion>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefInvATNatLes_PorInterno");

            entity.ToTable("RefInvATNaturalezaLesion");

            entity.HasIndex(e => e.Codigo, "RefInvATNatLes_PorCodigo");

            entity.HasIndex(e => e.Descripcion, "RefInvATNatLes_PorDescripcion");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefInvAtzonaCuerpoAfectadum>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefInvATZCA_PorInterno");

            entity.ToTable("RefInvATZonaCuerpoAfectada");

            entity.HasIndex(e => e.Codigo, "RefInvATZCA_PorCodigo");

            entity.HasIndex(e => e.Descripcion, "RefInvATZCA_PorDescripcion");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefLocalidad2>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefLocalidad2");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.LitProvincia)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefNaturalezaLesion>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefNaturalezaLesion");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.NaturalezaLesion)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefNomenclador>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Nom_X_Interno");

            entity.ToTable("RefNomenclador");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoGastos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TipoHonorarios)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefNomenclador2>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefNomenclador2");

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoGastos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TipoHonorarios)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefNominaTrabajadore>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefNomTra_PorInterno");

            entity.HasIndex(e => e.EmpleadorCuit, "RefNomTra_PorEmpleadorCUIT");

            entity.HasIndex(e => e.EstablecimientoNumero, "RefNomTra_PorEstablecimientoNumero");

            entity.HasIndex(e => e.TrabajadorCuil, "RefNomTra_PorTrabajadorCUIL");

            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.TrabajadorCuil).HasColumnName("TrabajadorCUIL");
            entity.Property(e => e.TrabajoCategoria)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.TrabajoEsencial)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.TrabajoHorario)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.TrabajoModalidad)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.TrabajoTarea)
                .HasMaxLength(127)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefObrasTipo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefObrTip_PorInterno");

            entity.HasIndex(e => e.Codigo, "RefObrTip_PorCodigo");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefPais>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Interno).HasColumnName("Codigo");
            entity.Property(e => e.Denominacion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Pais)
                .HasMaxLength(500)
                .IsUnicode(false);
        });
        
        modelBuilder.Entity<RefPrestadorEspecialidad>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoPrestadorEspecialidad");

            entity.ToTable("RefPrestadorEspecialidad");

            entity.HasIndex(e => new { e.EspecialidadInterno, e.PrestadorInterno }, "PorEspecialidadPrestador").IsUnique();

            entity.HasIndex(e => new { e.PrestadorInterno, e.EspecialidadInterno }, "PorPrestadorEspecialidad").IsUnique();

            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Referente)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
        });
        
        modelBuilder.Entity<RefPrestadorLocacion>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefPreLoc_PorInterno");

            entity.ToTable("RefPrestadorLocacion");
        });

        modelBuilder.Entity<RefPreventor>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoPreventor");

            entity.ToTable("RefPreventor");

            entity.HasIndex(e => e.Cuit, "PorCUITPreventor").IsUnique();

            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.EsCapitadora)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefPreventorCapitadora>(entity =>
        {
            entity.HasKey(e => e.InternoPc).HasName("PorInternoRefCapitadoraPrevent");

            entity.ToTable("RefPreventorCapitadora");

            entity.HasIndex(e => new { e.Capitadora, e.Preventor }, "PorCapitadora");

            entity.HasIndex(e => e.Preventor, "PorPreventor");

            entity.Property(e => e.InternoPc).HasColumnName("InternoPC");
        });

        modelBuilder.Entity<RefPreventorZona>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoPreventorZona");

            entity.ToTable("RefPreventorZona");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefProvCaja>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProvCaja");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvConcepto>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PorcentajeIva).HasColumnName("PorcentajeIVA");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefProvEntidadFinanciera>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProvEntidadFinanciera");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvFormaPago>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProvFormaPago");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvMonedum>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvMovimientosTipo>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvSituacionIva>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProvSituacionIVA");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvTiposRetencion>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProvTiposRetencion");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProveedor>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProveedor");

            entity.Property(e => e.Cbu)
                .HasMaxLength(22)
                .IsUnicode(false)
                .HasColumnName("CBU");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RefProvSituacionIva).HasColumnName("RefProvSituacionIVA");
        });

        modelBuilder.Entity<RefProveedorRubro>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProveedorRubro");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProveedorRubroTipo>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProveedorRubroTipo");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefProvinciaDepartamento>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RefProvinciaDepartamento");

            entity.Property(e => e.LitProvincia)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefReclamoConsultaOrigen>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaOrigen");

            entity.ToTable("RefReclamoConsultaOrigen");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefReclamoConsultaSector>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaSector");

            entity.ToTable("RefReclamoConsultaSector");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefReclamoConsultaTema>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTema");

            entity.ToTable("RefReclamoConsultaTema");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Destinatarios)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefReclamoConsultaTemaCategorium>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTemaCategoria");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefReclamoConsultaTemaSector>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTemaSector");

            entity.ToTable("RefReclamoConsultaTemaSector");
        });

        modelBuilder.Entity<RefReclamoConsultaTipoTramite>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoReclamoConsultaTipoTramite");

            entity.ToTable("RefReclamoConsultaTipoTramite");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<RefRelacionesLaboralesMovimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefRelLabMov_PorInterno");

            entity.HasIndex(e => e.Codigo, "RefRelLabMov_PorCodigo");

            entity.HasIndex(e => e.Descripcion, "RefRelLabMov_PorDescripcion");

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefRelacionesLaboralesSituacionesBaja>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefRelLabSitBaja_PorInterno");

            entity.ToTable("RefRelacionesLaboralesSituacionesBaja");

            entity.HasIndex(e => e.Codigo, "RefRelLabSitBaja_PorCodigo");

            entity.HasIndex(e => e.Descripcion, "RefRelLabSitBaja_PorDescripcion");

            entity.HasIndex(e => e.Tipo, "RefRelLabSitBaja_PorTipo");

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefSector>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoRefSector");

            entity.ToTable("RefSector");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });
        
        modelBuilder.Entity<RefVisitasIncumplimientosMotivo>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RefVisIncMot_PorInterno");

            entity.HasIndex(e => new { e.Categoria, e.Codigo }, "RefVisIncMot_PorCategoria");

            entity.HasIndex(e => new { e.Codigo, e.Categoria }, "RefVisIncMot_PorCodigo").IsUnique();

            entity.HasIndex(e => e.Descripcion, "RefVisIncMot_PorDescripcion");

            entity.Property(e => e.Categoria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Normativas)
                .HasMaxLength(127)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefZonaCuerpoAfectadum>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Interno).ValueGeneratedNever();
            entity.Property(e => e.ZonaCuerpoAfectada)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RefZonaPreventor>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PorInternoRefZonaPreventor");

            entity.ToTable("RefZonaPreventor");

            entity.Property(e => e.LitProvincia)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });
        
        modelBuilder.Entity<ReferenteDomicilio>(entity =>
        {
            entity.HasKey(e => e.DomiciliosId);

            entity.ToTable("ReferenteDomicilio");

            entity.Property(e => e.DomiciliosId).ValueGeneratedNever();
            entity.Property(e => e.Calle)
                .HasMaxLength(51)
                .IsFixedLength();
            entity.Property(e => e.Direccion)
                .HasMaxLength(101)
                .IsFixedLength();
            entity.Property(e => e.EstadoDomicilio)
                .HasMaxLength(41)
                .IsFixedLength();
            entity.Property(e => e.Localidad)
                .HasMaxLength(51)
                .IsFixedLength();
            entity.Property(e => e.Provincia)
                .HasMaxLength(31)
                .IsFixedLength();
            entity.Property(e => e.TipoDomicilio)
                .HasMaxLength(11)
                .IsFixedLength();
        });

        modelBuilder.Entity<RelacionesLaborale>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("RelLab_PorInterno");

            entity.HasIndex(e => e.AfiprelacionesLaboralesInterno, "RelLab_PorAFIPRelacionesLaboralesInterno");

            entity.HasIndex(e => e.AfipArchivoInterno, "RelLab_PorAfipArchivoInterno");

            entity.HasIndex(e => e.SituacionBajaCodigo, "RelLab_PorBajaSituacionCodigo");

            entity.HasIndex(e => e.EmpleadorCuit, "RelLab_PorEmpleadorCUIT");

            entity.HasIndex(e => e.MovimientoCodigo, "RelLab_PorMovimientoCodigo");

            entity.HasIndex(e => e.MovimientoFechaHora, "RelLab_PorMovimientoFechaHora");

            entity.HasIndex(e => e.TrabajadorCuil, "RelLab_PorTrabajadorCUIL");

            entity.Property(e => e.ActividadCodigo)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.AfiprelacionesLaboralesInterno).HasColumnName("AFIPRelacionesLaboralesInterno");
            entity.Property(e => e.AltaClaveFechaHora).HasColumnType("datetime");
            entity.Property(e => e.AltaClaveRegistro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AportesRegimen)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.BajaClaveFechaHora).HasColumnType("datetime");
            entity.Property(e => e.BajaClaveRegistro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CategoriaProfesionalCodigo)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.Cct)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CCT");
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.FormularioAgropecuarioNumero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ModalidadContratoCodigo)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.MovimientoCodigo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.ObraSocialCodigo)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PuestoDesempeniadoCodigo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.RectificacionMarca)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ServicioTipo)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.SituacionBajaCodigo)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.TrabajadorApellidoNombre)
                .HasMaxLength(55)
                .IsUnicode(false);
            entity.Property(e => e.TrabajadorCuil).HasColumnName("TrabajadorCUIL");
        });

        modelBuilder.Entity<RespuestaContratista>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.Property(e => e.Contratista)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CUIT).HasColumnName("CUIT");
            entity.Property(e => e.EstadoAccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoSituacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });
        
        modelBuilder.Entity<RespuestasFormularioRel>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("ResForRel_PorInterno");

            entity.ToTable("RespuestasFormularioRel");
        });

        modelBuilder.Entity<RespuestaGremio>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RespuestasGremio");

            entity.Property(e => e.EstadoAccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoSituacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RespuestaResponsable>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("RespuestasResponsable");

            entity.Property(e => e.Cargo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CUIT).HasColumnName("CUIT");
            entity.Property(e => e.EntidadOtorganteTitulo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EstadoAccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoSituacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Matricula)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Responsable)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TituloHabilitante)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Sistema>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Sis_PorInterno");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TasasUniforme>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("TasUni_x_Interno");

            entity.ToTable("TasasUniforme");

            entity.HasIndex(e => e.CoberturaPeriodoDesde, "TasUni_x_CoberturaPeriodoDesde");

            entity.Property(e => e.Porcentaje).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuariosId);

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Usuario1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Usuario");
        });

        modelBuilder.Entity<UsuariosWeb>(entity =>
        {
            entity.ToTable("UsuariosWeb");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.EMail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("eMail");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Usuario)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAfipTransferencia>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAfipTransferencias");

            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.IndDbCr)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<VAvisoObra>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAvisoObra");

            entity.Property(e => e.ActAlbanileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAltaMediaTension)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAscensores)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActDemolicion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActElectricidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActEstructMetalicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActExcavacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActHa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ActHA");
            entity.Property(e => e.ActInstalaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMayorMilSupCubierta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMediosIzaje)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMontajesElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActOtros)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ActPintura)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActSilletas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifComerciales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifOficinas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifPisosMultiples)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEscuelas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqHospitales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqUrbanizacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqViviendas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DireccionCalleRuta)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.DireccionCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("DireccionCPA");
            entity.Property(e => e.DireccionDeptoPartido)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionLocalidad)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionNumero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DuctosEstaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosTuberias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IngCivAeropuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAlcantarillas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAutopistas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCalles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCaminos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrFerroviarias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrHidraulicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuentes)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivTuneles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Interno).ValueGeneratedOnAdd();
            entity.Property(e => e.MonIndDestileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndGenElectrica)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndManufUrbana)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndMineria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("_ObraTipo");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OperacionTipo1)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("_OperacionTipo");
            entity.Property(e => e.OtrasConstExcavaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstAireAcon)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstHidrGas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstReparaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesComunicaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesTransElectAv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectAV");
            entity.Property(e => e.RedesTransElectBv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectBV");
        });

        modelBuilder.Entity<VAvisoObraUltimo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAvisoObraUltimo");

            entity.Property(e => e.ActAlbanileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAltaMediaTension)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAscensores)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActDemolicion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActElectricidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActEstructMetalicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActExcavacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActHa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ActHA");
            entity.Property(e => e.ActInstalaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMayorMilSupCubierta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMediosIzaje)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMontajesElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActOtros)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ActPintura)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActSilletas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifComerciales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifOficinas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifPisosMultiples)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEscuelas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqHospitales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqUrbanizacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqViviendas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DireccionCalleRuta)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.DireccionCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("DireccionCPA");
            entity.Property(e => e.DireccionDeptoPartido)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionLocalidad)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionNumero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DuctosEstaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosTuberias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IngCivAeropuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAlcantarillas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAutopistas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCalles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCaminos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrFerroviarias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrHidraulicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuentes)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivTuneles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndDestileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndGenElectrica)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndManufUrbana)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndMineria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("_ObraTipo");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OperacionTipo1)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("_OperacionTipo");
            entity.Property(e => e.OtrasConstExcavaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstAireAcon)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstHidrGas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstReparaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesComunicaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesTransElectAv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectAV");
            entity.Property(e => e.RedesTransElectBv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectBV");
        });

        modelBuilder.Entity<VAvisoObraUltimoConfirmado>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAvisoObraUltimoConfirmado");

            entity.Property(e => e.ActAlbanileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAltaMediaTension)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActAscensores)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActDemolicion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActElectricidad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActEstructMetalicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActExcavacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActHa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ActHA");
            entity.Property(e => e.ActInstalaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMayorMilSupCubierta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMediosIzaje)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActMontajesElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActOtros)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ActPintura)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ActSilletas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifComerciales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifOficinas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEdifPisosMultiples)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqEscuelas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqHospitales)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqUrbanizacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ArqViviendas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DireccionCalleRuta)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.DireccionCpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("DireccionCPA");
            entity.Property(e => e.DireccionDeptoPartido)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionLocalidad)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.DireccionNumero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DuctosEstaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DuctosTuberias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IngCivAeropuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAlcantarillas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivAutopistas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCalles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivCaminos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrFerroviarias)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivObrHidraulicas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuentes)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivPuertos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngCivTuneles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndDestileria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndGenElectrica)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndManufUrbana)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndMineria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MonIndOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ObraTipo1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("_ObraTipo");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.OperacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OperacionTipo1)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("_OperacionTipo");
            entity.Property(e => e.OtrasConstExcavaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstAireAcon)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstElectro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstInstHidrGas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OtrasConstReparaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesComunicaciones)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesOtros)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RedesTransElectAv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectAV");
            entity.Property(e => e.RedesTransElectBv)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RedesTransElectBV");
        });

        modelBuilder.Entity<VCapitadora>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vCapitadora");

            entity.Property(e => e.ActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EsCapitadora)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VCapitadoraZona>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vCapitadoraZona");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
        });

        modelBuilder.Entity<VCcmmcaso>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vCCMMCasos");

            entity.Property(e => e.AfiSrtlProvinciaId).HasColumnName("Afi_SRTL_ProvinciaId");
            entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
            entity.Property(e => e.DenAfiNombre)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("Den_AfiNombre");
            entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
            entity.Property(e => e.DenEmpOcCodLocalidad)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Den_EmpOcCodLocalidad");
            entity.Property(e => e.DenEmpRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("Den_EmpRazonSocial");
            entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
            entity.Property(e => e.DenSiniestroTipo)
                .HasMaxLength(30)
                .IsFixedLength()
                .HasColumnName("Den_SiniestroTipo");
            entity.Property(e => e.EmpOcSrtlProvinciaId).HasColumnName("EmpOc_SRTL_ProvinciaId");
            entity.Property(e => e.EmpSrtlProvinciaId).HasColumnName("Emp_SRTL_ProvinciaId");
            entity.Property(e => e.EstSrtlProvinciaId).HasColumnName("Est_SRTL_ProvinciaId");
            entity.Property(e => e.EstadoDescripcion)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("_EstadoDescripcion");
            entity.Property(e => e.Expediente)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.HonLetrApellidoNombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HonLetrCuil).HasColumnName("HonLetrCUIL");
            entity.Property(e => e.HonLetrDomicilioElectronico)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HonLetrTelefono)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.RefCcmmmotDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("RefCCMMMot_Descripcion");
            entity.Property(e => e.RefCcmmtipDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("RefCCMMTip_Descripcion");
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<VComercializador>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vComercializador");

            entity.Property(e => e.AplicaIva).HasColumnName("AplicaIVA");
            entity.Property(e => e.CanalInterviniente)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.Email)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.Matricula)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Movil)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.ReferenteActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Referente_ActividadPrincipal");
            entity.Property(e => e.ReferenteCodLocalidadPostal).HasColumnName("Referente_CodLocalidadPostal");
            entity.Property(e => e.ReferenteCodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_CodLocalidadSRT");
            entity.Property(e => e.ReferenteDomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioCalle");
            entity.Property(e => e.ReferenteDomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioDpto");
            entity.Property(e => e.ReferenteDomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioEntreCalle1");
            entity.Property(e => e.ReferenteDomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioEntreCalle2");
            entity.Property(e => e.ReferenteDomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioNro");
            entity.Property(e => e.ReferenteDomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioPiso");
            entity.Property(e => e.ReferenteEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Referente_email");
            entity.Property(e => e.ReferenteEstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_EstadoClave");
            entity.Property(e => e.ReferenteFechaNacimiento).HasColumnName("Referente_FechaNacimiento");
            entity.Property(e => e.ReferenteIdActividadPrincipal).HasColumnName("Referente_IdActividadPrincipal");
            entity.Property(e => e.ReferenteIdPersona).HasColumnName("Referente_IdPersona");
            entity.Property(e => e.ReferenteNroDocumento).HasColumnName("Referente_NroDocumento");
            entity.Property(e => e.ReferenteRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Referente_RazonSocial");
            entity.Property(e => e.ReferenteSrtlocalidadInterno).HasColumnName("Referente_SRTLocalidadInterno");
            entity.Property(e => e.ReferenteTelefonos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Referente_Telefonos");
            entity.Property(e => e.ReferenteTipoClave)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_TipoClave");
            entity.Property(e => e.ReferenteTipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_TipoDocumento");
            entity.Property(e => e.ReferenteTipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_TipoPersona");
            entity.Property(e => e.Interno).HasColumnName("SRTComercializadorInterno");
            entity.Property(e => e.Telefono)
                .HasMaxLength(31)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VComercializadorCuentaCorriente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vComercializadorCuentaCorriente");

            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.Origen)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
            entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
            entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
        });

        modelBuilder.Entity<VComercializadorCuentaCorrienteResuman>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vComercializadorCuentaCorrienteResumen");

            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
            entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
            entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
        });

        modelBuilder.Entity<VComercializadorPeriodosPago>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vComercializadorPeriodosPagos");

            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
            entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
            entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
        });

        modelBuilder.Entity<VDdjjafiliado>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vDDJJAfiliado");
        });

        modelBuilder.Entity<VDdjjempresa>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vDDJJEmpresa");
        });

        modelBuilder.Entity<VDemandasJudiciale>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vDemandasJudiciales");

            entity.Property(e => e.AccidentePrevio)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AltaProfMediacionPrevia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CasoDudoso)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CoberturaPmi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CoberturaPMI");
            entity.Property(e => e.DemJudActJudExpedienteNro)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("DemJudActJud_ExpedienteNro");
            entity.Property(e => e.DemJudActJudInterno).HasColumnName("DemJudActJud_Interno");
            entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
            entity.Property(e => e.DenAfiNombre)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("Den_AfiNombre");
            entity.Property(e => e.DenDenunciaNro).HasColumnName("Den_DenunciaNro");
            entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
            entity.Property(e => e.DenEmpRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("Den_EmpRazonSocial");
            entity.Property(e => e.DenInterno).HasColumnName("Den_Interno");
            entity.Property(e => e.DenSinAltaMedicaFecha).HasColumnName("DenSin_AltaMedicaFecha");
            entity.Property(e => e.DenSinInterno).HasColumnName("DenSin_Interno");
            entity.Property(e => e.DenSinSiniestroFecha).HasColumnName("DenSin_SiniestroFecha");
            entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
            entity.Property(e => e.DenSiniestroTipo)
                .HasMaxLength(30)
                .IsFixedLength()
                .HasColumnName("Den_SiniestroTipo");
            entity.Property(e => e.DocumentacionTipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IngresoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.MediacionConciliada)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NotiSrtanexoArchivos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTAnexoArchivos");
            entity.Property(e => e.NotiSrtanexoArchivosFecha).HasColumnName("NotiSRTAnexoArchivosFecha");
            entity.Property(e => e.NotiSrtanexoArchivosPlazo).HasColumnName("NotiSRTAnexoArchivosPlazo");
            entity.Property(e => e.NotiSrtcambiaLetradoPerito)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCambiaLetradoPerito");
            entity.Property(e => e.NotiSrtcambiaLetradoPeritoFecha).HasColumnName("NotiSRTCambiaLetradoPeritoFecha");
            entity.Property(e => e.NotiSrtcambiaLetradoPeritoPlazo).HasColumnName("NotiSRTCambiaLetradoPeritoPlazo");
            entity.Property(e => e.NotiSrtcargaDatosSistema)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCargaDatosSistema");
            entity.Property(e => e.NotiSrtcargaDatosSistemaFecha).HasColumnName("NotiSRTCargaDatosSistemaFecha");
            entity.Property(e => e.NotiSrtcargaDatosSistemaPlazo).HasColumnName("NotiSRTCargaDatosSistemaPlazo");
            entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientes)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCargaProfesionalesIntervinientes");
            entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesFecha).HasColumnName("NotiSRTCargaProfesionalesIntervinientesFecha");
            entity.Property(e => e.NotiSrtcargaProfesionalesIntervinientesPlazo).HasColumnName("NotiSRTCargaProfesionalesIntervinientesPlazo");
            entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferibles)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTCargarDatosObligatoriosDiferibles");
            entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesFecha).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesFecha");
            entity.Property(e => e.NotiSrtcargarDatosObligatoriosDiferiblesPlazo).HasColumnName("NotiSRTCargarDatosObligatoriosDiferiblesPlazo");
            entity.Property(e => e.NotiSrtinformarActuacionJudicial)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTInformarActuacionJudicial");
            entity.Property(e => e.NotiSrtinformarDictamen)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NotiSRTInformarDictamen");
            entity.Property(e => e.NotiSrtinformarDictamenFecha).HasColumnName("NotiSRTInformarDictamenFecha");
            entity.Property(e => e.NotiSrtinformarDictamenPlazo).HasColumnName("NotiSRTInformarDictamenPlazo");
            entity.Property(e => e.Prioridad).HasColumnName("_Prioridad");
            entity.Property(e => e.ProximoPlazo).HasColumnName("_ProximoPlazo");
            entity.Property(e => e.RubricadoAsentarDatosSegunRaj).HasColumnName("RubricadoAsentarDatosSegunRAJ");
            entity.Property(e => e.RubricadoAsentarMediacionRaj).HasColumnName("RubricadoAsentarMediacionRAJ");
            entity.Property(e => e.SiniSinAltaRegistroMediacionRaj).HasColumnName("SiniSinAltaRegistroMediacionRAJ");
            entity.Property(e => e.SiniestroAlta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SiniestroRechazado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.UltimaModificacionFechaHora).HasColumnType("datetime");
        });

        modelBuilder.Entity<VDenunciaInvestigacionesAt>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vDenunciaInvestigacionesAT");

            entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
            entity.Property(e => e.DenAfiNombre)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("Den_AfiNombre");
            entity.Property(e => e.DenDenunciaNro).HasColumnName("Den_DenunciaNro");
            entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
            entity.Property(e => e.DenEmpRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("Den_EmpRazonSocial");
            entity.Property(e => e.DenInterno).HasColumnName("Den_Interno");
            entity.Property(e => e.DenSinInterno).HasColumnName("DenSin_Interno");
            entity.Property(e => e.DenSinRoamanio).HasColumnName("DenSin_ROAMAnio");
            entity.Property(e => e.DenSinRoaminterno).HasColumnName("DenSin_ROAMInterno");
            entity.Property(e => e.DenSinRoamnumero).HasColumnName("DenSin_ROAMNumero");
            entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
            entity.Property(e => e.DenSiniestroTipo)
                .HasMaxLength(30)
                .IsFixedLength()
                .HasColumnName("Den_SiniestroTipo");
            entity.Property(e => e.InvAtEstado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("InvAT_Estado");
            entity.Property(e => e.InvAtEstadoDescripcion)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("_InvAT_EstadoDescripcion");
            entity.Property(e => e.InvAtInterno).HasColumnName("InvAT_Interno");
            entity.Property(e => e.InvAtRealizada).HasColumnName("InvAT_Realizada");
            entity.Property(e => e.InvAtTipo).HasColumnName("InvAT_Tipo");
            entity.Property(e => e.Prioridad).HasColumnName("_Prioridad");
            entity.Property(e => e.RefRoamRoamdetalle)
                .HasMaxLength(500)
                .IsFixedLength()
                .HasColumnName("RefROAM_ROAMDetalle");
            entity.Property(e => e.RoamnumeroAnio)
                .HasMaxLength(4000)
                .HasColumnName("_ROAMNumeroAnio");
        });

        modelBuilder.Entity<VEmpleador>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vEmpleador");

            entity.Property(e => e.ActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Ciiu).HasColumnName("CIIU");
            entity.Property(e => e.Ciiusec1).HasColumnName("CIIUSec1");
            entity.Property(e => e.Ciiusec2).HasColumnName("CIIUSec2");
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.GrupoCiiu).HasColumnName("GrupoCIIU");
            entity.Property(e => e.Nombre1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.Nombre2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.NotificacionRgrl)
                .HasColumnType("datetime")
                .HasColumnName("NotificacionRGRL");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RefEmpInterno).HasColumnName("RefEmp_Interno");
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
            entity.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");
        });

        modelBuilder.Entity<VEmpleadorDdjj>(entity =>
        {
            entity.HasKey(e => e.Interno);
            entity.ToView("vEmpleadorDDJJ");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Ffep).HasColumnName("FFEP");
            entity.Property(e => e.OrigenDdjj)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("OrigenDDJJ");
            entity.Property(e => e.Presentacion)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrimaApagar).HasColumnName("PrimaAPagar");
            entity.Property(e => e.TotalDevengadoFfep).HasColumnName("TotalDevengadoFFEP");
            entity.Property(e => e.TotalPagadoFfep).HasColumnName("TotalPagadoFFEP");
        });
        
        modelBuilder.Entity<VEmpleadorPagosComercializador>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vEmpleadorPagosComercializador");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
            entity.Property(e => e.TotalConIva).HasColumnName("TotalConIVA");
            entity.Property(e => e.TotalSinIva).HasColumnName("TotalSinIVA");
        });

        modelBuilder.Entity<VExamenesPeriodico>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vExamenesPeriodicos");

            entity.Property(e => e.ConfirmacionRar)
                .HasColumnType("datetime")
                .HasColumnName("ConfirmacionRAR");
            entity.Property(e => e.Creacion).HasColumnType("datetime");
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoDescripcion)
                .HasMaxLength(18)
                .IsUnicode(false);
            entity.Property(e => e.FormulariosRarinterno).HasColumnName("FormulariosRARInterno");
            entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
            entity.Property(e => e.PrestadorRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Prioridad).HasColumnType("numeric(12, 0)");
        });

        modelBuilder.Entity<VExamenesPeriodicosTrabajadore>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vExamenesPeriodicosTrabajadores");

            entity.Property(e => e.Accion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AccionDescripcion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("Accion_Descripcion");
            entity.Property(e => e.AutDocDocumento).HasColumnName("AutDoc_Documento");
            entity.Property(e => e.AutDocNombre)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("AutDoc_Nombre");
            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.Finalizacion).HasColumnType("datetime");
            entity.Property(e => e.Ingreso).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1023)
                .IsUnicode(false);
            entity.Property(e => e.Sector)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.SrtsacDescripcion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("SRTSAC_DESCRIPCION");
        });

        modelBuilder.Entity<VExamenesPeriodicosTrabajadoresExamene>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vExamenesPeriodicosTrabajadoresExamenes");

            entity.Property(e => e.AutDocDocumento).HasColumnName("AutDoc_Documento");
            entity.Property(e => e.AutDocNombre)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("AutDoc_Nombre");
            entity.Property(e => e.ExaPerTraAccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ExaPerTra_Accion");
            entity.Property(e => e.ExaPerTraAccionDescripcion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ExaPerTra_Accion_Descripcion");
            entity.Property(e => e.ExaPerTraAgenteCodigo).HasColumnName("ExaPerTra_AgenteCodigo");
            entity.Property(e => e.ExaPerTraCuil).HasColumnName("ExaPerTra_CUIL");
            entity.Property(e => e.ExaPerTraExamenesPeriodicosInterno).HasColumnName("ExaPerTra_ExamenesPeriodicosInterno");
            entity.Property(e => e.ExaPerTraExposicionHoras).HasColumnName("ExaPerTra_ExposicionHoras");
            entity.Property(e => e.ExaPerTraFinalizacion)
                .HasColumnType("datetime")
                .HasColumnName("ExaPerTra_Finalizacion");
            entity.Property(e => e.ExaPerTraIngreso)
                .HasColumnType("datetime")
                .HasColumnName("ExaPerTra_Ingreso");
            entity.Property(e => e.ExaPerTraInterno).HasColumnName("ExaPerTra_Interno");
            entity.Property(e => e.ExaPerTraNombre)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("ExaPerTra_Nombre");
            entity.Property(e => e.ExaPerTraObservaciones)
                .HasMaxLength(1023)
                .IsUnicode(false)
                .HasColumnName("ExaPerTra_Observaciones");
            entity.Property(e => e.ExaPerTraOperador).HasColumnName("ExaPerTra_Operador");
            entity.Property(e => e.ExaPerTraSector)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("ExaPerTra_Sector");
            entity.Property(e => e.MovimientoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.NumeroUnico).HasColumnName("_NumeroUnico");
            entity.Property(e => e.Realizacion).HasColumnType("datetime");
            entity.Property(e => e.RefExaPerTipDescripcion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("RefExaPerTip_Descripcion");
            entity.Property(e => e.Resultado)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ResultadoDescripcion)
                .HasMaxLength(52)
                .IsUnicode(false)
                .HasColumnName("Resultado_Descripcion");
            entity.Property(e => e.SrtsacDescripcion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("SRTSAC_DESCRIPCION");
        });

        modelBuilder.Entity<VFirmante>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vFirmante");

            entity.Property(e => e.Cuil).HasColumnName("CUIL");
            entity.Property(e => e.Denominacion)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.ReferenteActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Referente_ActividadPrincipal");
            entity.Property(e => e.ReferenteCodLocalidadPostal).HasColumnName("Referente_CodLocalidadPostal");
            entity.Property(e => e.ReferenteCodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_CodLocalidadSRT");
            entity.Property(e => e.ReferenteDomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioCalle");
            entity.Property(e => e.ReferenteDomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioDpto");
            entity.Property(e => e.ReferenteDomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioEntreCalle1");
            entity.Property(e => e.ReferenteDomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioEntreCalle2");
            entity.Property(e => e.ReferenteDomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioNro");
            entity.Property(e => e.ReferenteDomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Referente_DomicilioPiso");
            entity.Property(e => e.ReferenteEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Referente_email");
            entity.Property(e => e.ReferenteEstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_EstadoClave");
            entity.Property(e => e.ReferenteFechaNacimiento).HasColumnName("Referente_FechaNacimiento");
            entity.Property(e => e.ReferenteIdActividadPrincipal).HasColumnName("Referente_IdActividadPrincipal");
            entity.Property(e => e.ReferenteIdPersona).HasColumnName("Referente_IdPersona");
            entity.Property(e => e.ReferenteNroDocumento).HasColumnName("Referente_NroDocumento");
            entity.Property(e => e.ReferenteRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Referente_RazonSocial");
            entity.Property(e => e.ReferenteSrtlocalidadInterno).HasColumnName("Referente_SRTLocalidadInterno");
            entity.Property(e => e.ReferenteTelefonos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Referente_Telefonos");
            entity.Property(e => e.ReferenteTipoClave)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_TipoClave");
            entity.Property(e => e.ReferenteTipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_TipoDocumento");
            entity.Property(e => e.ReferenteTipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Referente_TipoPersona");
            entity.Property(e => e.SrtfirmantePolizaInterno).HasColumnName("SRTFirmantePolizaInterno");
        });

        modelBuilder.Entity<VFormulariosRar>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vFormulariosRAR");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaPresentacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<VPesecaratula>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vPESECaratula");

            entity.Property(e => e.AlertaIgeempleador).HasColumnName("AlertaIGEEmpleador");
            entity.Property(e => e.AlertaIgesrt).HasColumnName("AlertaIGESRT");
            entity.Property(e => e.AlertaNotificacionSrt).HasColumnName("AlertaNotificacionSRT");
            entity.Property(e => e.AlertaPrs).HasColumnName("AlertaPRS");
            entity.Property(e => e.AlertaPrssrt).HasColumnName("AlertaPRSSRT");
            entity.Property(e => e.EmpleadorCorreo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmpleadorCuit).HasColumnName("EmpleadorCUIT");
            entity.Property(e => e.EmpleadorRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmpleadorTelefono)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExclusionObservaciones)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.Interno).ValueGeneratedOnAdd();
            entity.Property(e => e.NotificacionMuestraSrt).HasColumnName("NotificacionMuestraSRT");
        });

        modelBuilder.Entity<VPoliza>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vPoliza");

            entity.Property(e => e.AlicuotaCuotaVariable).HasColumnName("Alicuota_CuotaVariable");
            entity.Property(e => e.AlicuotaFfe).HasColumnName("Alicuota_FFE");
            entity.Property(e => e.AlicuotaNivel).HasColumnName("Alicuota_Nivel");
            entity.Property(e => e.AlicuotaPagoIlt).HasColumnName("Alicuota_PagoILT");
            entity.Property(e => e.AlicuotaSumaFija).HasColumnName("Alicuota_SumaFija");
            entity.Property(e => e.ArchivoBase64).IsUnicode(false);
            entity.Property(e => e.Bonificacion)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Ciiu).HasColumnName("CIIU");
            entity.Property(e => e.ClausulaPenal)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ComercializadorCuil).HasColumnName("Comercializador_CUIL");
            entity.Property(e => e.ComercializadorEmail)
                .HasMaxLength(63)
                .IsUnicode(false)
                .HasColumnName("Comercializador_Email");
            entity.Property(e => e.ComercializadorMatricula)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Comercializador_Matricula");
            entity.Property(e => e.ComercializadorMovil)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Comercializador_Movil");
            entity.Property(e => e.ComercializadorReferenteRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Comercializador_Referente_RazonSocial");
            entity.Property(e => e.ComercializadorTelefono)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Comercializador_Telefono");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.EmpleadorDenominacion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("Empleador_Denominacion");
            entity.Property(e => e.EmpleadorDomicilioAltura)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Empleador_Domicilio_Altura");
            entity.Property(e => e.EmpleadorDomicilioCalle)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("Empleador_Domicilio_Calle");
            entity.Property(e => e.EmpleadorDomicilioCp).HasColumnName("Empleador_Domicilio_CP");
            entity.Property(e => e.EmpleadorDomicilioDepto)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Empleador_Domicilio_Depto");
            entity.Property(e => e.EmpleadorDomicilioLocalidadCodigo).HasColumnName("Empleador_Domicilio_Localidad_Codigo");
            entity.Property(e => e.EmpleadorDomicilioLocalidadDescripcion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("Empleador_Domicilio_Localidad_Descripcion");
            entity.Property(e => e.EmpleadorDomicilioPiso)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Empleador_Domicilio_Piso");
            entity.Property(e => e.EmpleadorDomicilioProvinciaCodigo).HasColumnName("Empleador_Domicilio_Provincia_Codigo");
            entity.Property(e => e.EmpleadorDomicilioProvinciaDescripcion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("Empleador_Domicilio_Provincia_Descripcion");
            entity.Property(e => e.EmpleadorEmail)
                .HasMaxLength(63)
                .IsUnicode(false)
                .HasColumnName("Empleador_Email");
            entity.Property(e => e.EmpleadorMovil)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Empleador_Movil");
            entity.Property(e => e.EmpleadorTelefono)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("Empleador_Telefono");
            entity.Property(e => e.EstadoCodigo).HasColumnName("Estado_Codigo");
            entity.Property(e => e.EstadoFecha)
                .HasColumnType("datetime")
                .HasColumnName("Estado_Fecha");
            entity.Property(e => e.FirmanteArtCuil).HasColumnName("FirmanteART_CUIL");
            entity.Property(e => e.FirmanteArtDenominacion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("FirmanteART_Denominacion");
            entity.Property(e => e.FirmanteArtinterno).HasColumnName("FirmanteARTInterno");
            entity.Property(e => e.FirmanteEmpleadorCuil).HasColumnName("FirmanteEmpleador_CUIL");
            entity.Property(e => e.FirmanteEmpleadorDenominacion)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("FirmanteEmpleador_Denominacion");
            entity.Property(e => e.MovimientoCodigoOperacion).HasColumnName("Movimiento_CodigoOperacion");
            entity.Property(e => e.MovimientoFecha)
                .HasColumnType("datetime")
                .HasColumnName("Movimiento_Fecha");
            entity.Property(e => e.MovimientoPdmId).HasColumnName("Movimiento_PdmId");
            entity.Property(e => e.ReferenciaArt)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("ReferenciaART");
            entity.Property(e => e.SrtcomercializadorInterno).HasColumnName("SRTComercializadorInterno");
            entity.Property(e => e.Interno).HasColumnName("SRTPolizaInterno");
            entity.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
            entity.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");
        });

        modelBuilder.Entity<VPrestador>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vPrestador");

            entity.Property(e => e.ActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CertificadoSss).HasColumnName("CertificadoSSS");
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.RCuit).HasColumnName("rCuit");
            entity.Property(e => e.RInterno).HasColumnName("rInterno");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Referente)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VPreventor>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vPreventor");

            entity.Property(e => e.ActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EsCapitadora)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProvCtaCteProveedor>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vProvCtaCteProveedor");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Letra)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(24)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProvEntidadFinanciera>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vProvEntidadFinanciera");

            entity.Property(e => e.ActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProveedor>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vProveedor");

            entity.Property(e => e.ActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Cbu)
                .HasMaxLength(22)
                .IsUnicode(false)
                .HasColumnName("CBU");
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RefProvSituacionIva).HasColumnName("RefProvSituacionIVA");
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoClave)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false);
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VRefEmpleadorRegimene>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vRefEmpleadorRegimenes");

            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Interno).ValueGeneratedOnAdd();
            entity.Property(e => e.TipoRegimen)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TipoRegimen1)
                .HasMaxLength(21)
                .IsUnicode(false)
                .HasColumnName("_TipoRegimen");
        });

        modelBuilder.Entity<VRefEstablecimiento>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vRefEstablecimiento");

            entity.Property(e => e.Ciiu).HasColumnName("CIIU");
            entity.Property(e => e.Ciiu2).HasColumnName("CIIU2");
            entity.Property(e => e.CodLocalidadSrt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CodLocalidadSRT");
            entity.Property(e => e.Cp).HasColumnName("CP");
            entity.Property(e => e.Cpa)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("CPA");
            entity.Property(e => e.Cuit).HasColumnName("CUIT");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioCalle)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioDpto)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioNro)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DomicilioPiso)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EstadoAccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.EstadoSituacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RefActividadPrincipal)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Ref_ActividadPrincipal");
            entity.Property(e => e.RefCodLocalidadPostal).HasColumnName("Ref_CodLocalidadPostal");
            entity.Property(e => e.RefCodLocalidadSrt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Ref_CodLocalidadSRT");
            entity.Property(e => e.RefDomicilioCalle)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Ref_DomicilioCalle");
            entity.Property(e => e.RefDomicilioDpto)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Ref_DomicilioDpto");
            entity.Property(e => e.RefDomicilioEntreCalle1)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Ref_DomicilioEntreCalle1");
            entity.Property(e => e.RefDomicilioEntreCalle2)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("Ref_DomicilioEntreCalle2");
            entity.Property(e => e.RefDomicilioNro)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Ref_DomicilioNro");
            entity.Property(e => e.RefDomicilioPiso)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Ref_DomicilioPiso");
            entity.Property(e => e.RefEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Ref_email");
            entity.Property(e => e.RefEstadoClave)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Ref_EstadoClave");
            entity.Property(e => e.RefFechaNacimiento).HasColumnName("Ref_FechaNacimiento");
            entity.Property(e => e.RefIdActividadPrincipal).HasColumnName("Ref_IdActividadPrincipal");
            entity.Property(e => e.RefIdPersona).HasColumnName("Ref_IdPersona");
            entity.Property(e => e.RefInterno).HasColumnName("Ref_Interno");
            entity.Property(e => e.RefNroDocumento).HasColumnName("Ref_NroDocumento");
            entity.Property(e => e.RefRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Ref_RazonSocial");
            entity.Property(e => e.RefTelefonos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Ref_Telefonos");
            entity.Property(e => e.RefTipoClave)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Ref_TipoClave");
            entity.Property(e => e.RefTipoDocumento)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Ref_TipoDocumento");
            entity.Property(e => e.RefTipoPersona)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("Ref_TipoPersona");
            entity.Property(e => e.SrtlocalidadInterno).HasColumnName("SRTLocalidadInterno");
            entity.Property(e => e.Telefono)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Vinculado)
                .HasMaxLength(127)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VRefVisitasIncumplimientosMotivo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vRefVisitasIncumplimientosMotivos");

            entity.Property(e => e.Categoria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CategoriaDescripcion)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("_CategoriaDescripcion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Interno).ValueGeneratedOnAdd();
            entity.Property(e => e.Normativas)
                .HasMaxLength(127)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VSiniestro>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vSiniestro");

            entity.Property(e => e.AfiCuil).HasColumnName("AfiCUIL");
            entity.Property(e => e.AfiNombre)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.EmpRazonSocial)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
            entity.Property(e => e.PrestadorRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SiniestroTipo)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.TipoAccidente)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<VSiniestrosEmpleador>(entity =>
        {
            entity.HasKey(e => e.Interno);
            entity.ToView("vSiniestrosEmpleador");

            entity.Property(e => e.Diagnostico)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmpCuit).HasColumnName("EmpCUIT");
            entity.Property(e => e.Establecimiento).HasMaxLength(162);
            entity.Property(e => e.Prestador).IsUnicode(false);
            entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.SiniestroCategoria)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.SiniestroFechaHora).HasColumnType("datetime");
            entity.Property(e => e.TipoSiniestro)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.TrabCuil).HasColumnName("TrabCUIL");
            entity.Property(e => e.TrabNombre)
                .HasMaxLength(100)
                .IsFixedLength();
        });
        
        modelBuilder.Entity<VSiniestrosEmpleadorInstancia>(entity =>
        {
            entity.HasKey(e => e.Interno);
            entity.ToView("vSiniestrosEmpleadorInstancias");

            entity.Property(e => e.ComentarioInstancia)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.EstadoInstancia)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.FechaHoraInstancia).HasColumnType("datetime");
            entity.Property(e => e.Interno).ValueGeneratedOnAdd();
            entity.Property(e => e.ProximoControlMedicoFechaHora).HasColumnType("datetime");
            entity.Property(e => e.TipoInstancia)
                .HasMaxLength(50)
                .IsUnicode(false);
        });
        
        modelBuilder.Entity<VSiniestrosWeb>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vSiniestrosWeb");

            entity.Property(e => e.AgenteCausanteEp)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("AgenteCausanteEP");
            entity.Property(e => e.AgenteMaterialAt)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.AgenteMaterialEp)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("AgenteMaterialEP");
            entity.Property(e => e.ApellidoNombre)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Cie10)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CIE10");
            entity.Property(e => e.Ciiu).HasColumnName("CIIU");
            entity.Property(e => e.Ciiudetalle)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("CIIUDetalle");
            entity.Property(e => e.Cronico)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DescripcionCie10)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DescripcionCIE10");
            entity.Property(e => e.EstProvDescr)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Establecimiento)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.EstablecimientoIdSrt)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EstablecimientoLocalidad)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.EstablecimientoLocalidadDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ExpedienteCcmm).HasColumnName("ExpedienteCCMM");
            entity.Property(e => e.FechaAltaMedica)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FechaDenuncia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FechaDictamen)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FechaOcurrencia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FormaAccidente)
                .HasMaxLength(127)
                .IsUnicode(false);
            entity.Property(e => e.LocalidadOcurrencia)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.LocalidadOcurrenciaDesc)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ModalidadDenuncia)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.NaturalezaLesion1)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NaturalezaLesion2)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NaturalezaLesion3)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ProvinciaOcurrenciaDes)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.Roam)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ROAM");
            entity.Property(e => e.SiniestroCodigo)
                .HasMaxLength(18)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.TipoIncapacidad)
                .HasMaxLength(4)
                .IsFixedLength();
            entity.Property(e => e.TomaConocimientoFecha)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ZonaAfectadaAt)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ZonaAfectadaEp)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("ZonaAfectadaEP");
        });
        
        modelBuilder.Entity<VVisita>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vVisitas");

            entity.Property(e => e.Actividad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
            entity.Property(e => e.EstabDescripcion).HasColumnName("_EstabDescripcion");
            entity.Property(e => e.Observaciones).HasColumnType("text");
            entity.Property(e => e.PersonaContactada)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PreventorCuit).HasColumnName("PreventorCUIT");
            entity.Property(e => e.Telefono)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.VEmplRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("vEmpl_RazonSocial");
            entity.Property(e => e.VPrevRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("vPrev_RazonSocial");
        });

        modelBuilder.Entity<VVisitasIncumplimiento>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vVisitasIncumplimientos");

            entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
            entity.Property(e => e.EstabDescripcion).HasColumnName("_EstabDescripcion");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.VEmplRazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("vEmpl_RazonSocial");
            entity.Property(e => e.VRefVisIncMotCategoria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("vRefVisIncMot_Categoria");
            entity.Property(e => e.VRefVisIncMotCategoriaDescripcion)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("vRefVisIncMot_CategoriaDescripcion");
            entity.Property(e => e.VRefVisIncMotCodigo).HasColumnName("vRefVisIncMot_Codigo");
            entity.Property(e => e.VRefVisIncMotDescripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("vRefVisIncMot_Descripcion");
            entity.Property(e => e.VRefVisIncMotNormativas)
                .HasMaxLength(127)
                .IsUnicode(false)
                .HasColumnName("vRefVisIncMot_Normativas");
        });

        modelBuilder.Entity<VersionElemento>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("VersionElemento");

            entity.Property(e => e.Caracteristica)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .IsFixedLength();
        });

        modelBuilder.Entity<VersionItem>(entity =>
        {
            entity.HasKey(e => e.Interno);

            entity.ToTable("VersionItem");

            entity.Property(e => e.Caracteristica)
                .HasMaxLength(1000)
                .IsFixedLength();
            entity.Property(e => e.Comentario)
                .HasMaxLength(2000)
                .IsFixedLength();
        });

        modelBuilder.Entity<VersionNumero>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("PK_ARTVersion");

            entity.ToTable("VersionNumero");

            entity.Property(e => e.Caracteristicas)
                .HasMaxLength(4000)
                .IsFixedLength();
        });

        modelBuilder.Entity<ViewConsultaCcmm>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_ConsultaCCMM");

            entity.Property(e => e.CcmmcasEstado).HasColumnName("CCMMCas_Estado");
            entity.Property(e => e.CcmmcasInterno).HasColumnName("CCMMCas_Interno");
            entity.Property(e => e.CcmmcasMotivoCodigo).HasColumnName("CCMMCas_MotivoCodigo");
            entity.Property(e => e.CcmmcasTipValDanAcuHomoNotificacionFecha).HasColumnName("CCMMCasTipValDan_AcuHomoNotificacionFecha");
            entity.Property(e => e.CcmmcasTipValDanAcuHomoPagoFecha).HasColumnName("CCMMCasTipValDan_AcuHomoPagoFecha");
            entity.Property(e => e.CcmmcasTipValDanAudHomoFechaHora)
                .HasColumnType("datetime")
                .HasColumnName("CCMMCasTipValDan_AudHomoFechaHora");
            entity.Property(e => e.CcmmcasTipValDanAudHomoMontoHomologado).HasColumnName("CCMMCasTipValDan_AudHomoMontoHomologado");
            entity.Property(e => e.CcmmcasTipValDanJunMediAcuerdo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CCMMCasTipValDan_JunMediAcuerdo");
            entity.Property(e => e.CcmmcasTipValDanJunMediFecha).HasColumnName("CCMMCasTipValDan_JunMediFecha");
            entity.Property(e => e.CcmmcasTipValDanJunMediLetrado)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CCMMCasTipValDan_JunMediLetrado");
            entity.Property(e => e.CcmmcasTipoCodigo).HasColumnName("CCMMCas_TipoCodigo");
            entity.Property(e => e.DenAfiCuil).HasColumnName("Den_AfiCUIL");
            entity.Property(e => e.DenAfiNombre)
                .HasMaxLength(100)
                .HasColumnName("Den_AfiNombre");
            entity.Property(e => e.DenEmpCuit).HasColumnName("Den_EmpCuit");
            entity.Property(e => e.DenEmpRazonSocial)
                .HasMaxLength(100)
                .HasColumnName("Den_EmpRazonSocial");
            entity.Property(e => e.DenSiniestroNro).HasColumnName("Den_SiniestroNro");
            entity.Property(e => e.SiniestroFechaHora).HasColumnType("datetime");
            entity.Property(e => e.SiniestroTipo).HasMaxLength(1);
            entity.Property(e => e.SrtpolNumero).HasColumnName("SRTPol_Numero");
        });

        modelBuilder.Entity<Visita>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("Vis_PorInterno");

            entity.Property(e => e.Actividad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
            entity.Property(e => e.Observaciones).HasColumnType("text");
            entity.Property(e => e.PersonaContactada)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PreventorCuit).HasColumnName("PreventorCUIT");
            entity.Property(e => e.Telefono)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisitasIncumplimiento>(entity =>
        {
            entity.HasKey(e => e.Interno).HasName("VisInc_PorInterno");

            entity.HasIndex(e => new { e.EmpresaCuit, e.EstablecimientoNumero }, "VisInc_PorEmpresaCUIT");

            entity.HasIndex(e => e.VisitasInterno, "VisInc_PorVisitasInterno");

            entity.Property(e => e.EmpresaCuit).HasColumnName("EmpresaCUIT");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(3000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwAtencionAlPublico>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_AtencionAlPublico");

            entity.Property(e => e.AfiliadoComentario)
                .HasMaxLength(500)
                .IsFixedLength();
            entity.Property(e => e.Apertura).HasColumnType("datetime");
            entity.Property(e => e.CategoriaDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Cierre).HasColumnType("datetime");
            entity.Property(e => e.ContactoNombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MedioDireccion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TemaDescripcion)
                .HasMaxLength(100)
                .IsFixedLength();
            entity.Property(e => e.TipoTramiteDescripcion)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<XC1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("xC1");

            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<XC2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("xC2");

            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<XC3>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("xC3");

            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<XC4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("xC4");

            entity.Property(e => e.CodConcepto)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<XDeterminativa>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("xDeterminativa");

            entity.Property(e => e.OrigRect)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        //OnModelCreatingPartial(modelBuilder);
        base.OnModelCreating(modelBuilder);

        #endregion

    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    private void RegistrarAuditoriaDatos(EntityEntry entity, string userId, EntityState entityState)
    {
        cambioDatos.Clear();

        IProperty idProp;
        object idValue;
        idProp = entity.OriginalValues.Properties.FirstOrDefault(x => x.Name == "GUID");

        if (entityState == EntityState.Modified)
        {
            idValue = entity.OriginalValues[idProp];
        }
        else
        {
            idValue = entity.CurrentValues[idProp];
        }

        var entityType = entity.Entity.GetType();
        var mapping = entity.Context.Model.FindEntityType(entityType);
        var auditoriaCambioDatos = new Dictionary<string, object>
        {
            { "Usuario", userId },
            { "Tabla", mapping!.GetTableName()! },
            { "TablaIdentificador", (Guid)idValue },
            { "Accion", GetAccion(entity.State.ToString()) },
            { "Timestamp", DateTime.Now },
            { "Cambios", GetChanges(entity, entityState) }
        };

        cambioDatos.Add(auditoriaCambioDatos);
    }

    private static string GetChanges(EntityEntry entity, EntityState entityState)
    {
        var ignoreCols = new List<string>() { "Id", "GUID", "CreatedBy", "LasModifiedBy", "CreatedDate", "LastModifiedDate", "LastModifiedBy" };
        if (entityState == EntityState.Added)
        {
            ignoreCols.AddRange(new List<string>() { "DeletedDate", "DeletedObs" });
        }
        var changes = new StringBuilder();

        if (entityState == EntityState.Modified)
        {
            foreach (var property in entity.OriginalValues.Properties)
            {
                if (!ignoreCols.Contains(property.Name))
                {
                    var originalValue = entity.OriginalValues[property];
                    var currentValue = entity.CurrentValues[property];
                    if (!Equals(originalValue, currentValue))
                    {
                        changes.AppendLine($"{property.Name}: De '{originalValue}' a '{currentValue}'");
                    }
                }
            }
        }
        else
        {
            foreach (var property in entity.OriginalValues.Properties)
            {
                if (!ignoreCols.Contains(property.Name))
                {
                    var currentValue = entity.CurrentValues[property];
                    changes.AppendLine($"{property.Name}: '{currentValue}'");
                }
            }
            ;
        }
        return changes.ToString();
    }

    private static string GetAccion(string entityState)
    {
        switch (entityState)
        {
            case "Added":
                return "Agrega";

            case "Modified":
                return "Modifica";
            default:
                return string.Empty;
        }
    }

    private async Task GrabarAuditorias()
    {
        if (cambioDatos.Count == 0)
            return;

        var connectionString = _configuration.GetConnectionString("AuditoriaConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            return;

        const string sql = @"
            INSERT INTO [AuditoriaCambiosDatos]
                ([Usuario], [Tabla], [TablaIdentificador], [Accion], [Cambios])
            VALUES
                (@Usuario, @Tabla, @TablaIdentificador, @Accion, @Cambios);";

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        try
        {
            foreach (var cambio in cambioDatos)
            {
                await connection.ExecuteAsync(sql, cambio);
            }
        }
        finally
        {
            connection.Close();
            connection.Dispose();
            cambioDatos.Clear();
        }
    }
}
