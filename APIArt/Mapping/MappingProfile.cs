using APIArt.core.Models;
using APIArt.core.Models.CertificadosCoberturaLog;
using APIArt.core.Models.Denuncias;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.Denuncias.Commands.Create;
using APIArt.logic.Features.Denuncias.Commands.Patch;
using APIArt.logic.Features.FormulariosRAR.Commands.Create;
using APIArt.logic.Features.FormulariosRAR.Commands.Patch;
using APIArt.logic.Features.FormulariosRAR.Commands.Update;
using APIArt.logic.Features.FormulariosRGRL.Commands.Create;
using APIArt.logic.Features.FormulariosRGRL.Commands.Patch;
using APIArt.logic.Features.FormulariosRGRL.Commands.Update;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.Denuncias.Commands.Update;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Create;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Update;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Create;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Update;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Create;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Update;
using AutoMapper;

namespace APIArt.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        #region Models to Vms

        CreateMap<ReferenteDato, EmpresaVm>()
            .ForMember(dest => dest.Nombre1, opt => opt.MapFrom(src => src.RefEmpleador.Nombre1.Trim()))
            .ForMember(dest => dest.Nombre2, opt => opt.MapFrom(src => src.RefEmpleador.Nombre2.Trim()))
            .ForMember(dest => dest.Ciiu, opt => opt.MapFrom(src => src.RefEmpleador.Ciiu.Value))
            .ForMember(dest => dest.CuilFirmante1, opt => opt.MapFrom(src => src.RefEmpleador.CuilFirmante1))
            .ForMember(dest => dest.CuilFirmante2, opt => opt.MapFrom(src => src.RefEmpleador.CuilFirmante2))
            .ForMember(dest => dest.PolizaNro, opt => opt.MapFrom(src => src.RefEmpleador.PolizaNro.Value))
            .ForMember(dest => dest.NotificacionRgrl, opt => opt.MapFrom(src => src.RefEmpleador.NotificacionRgrl.Value))
            .ForMember(dest => dest.Ciiusec1, opt => opt.MapFrom(src => src.RefEmpleador.Ciiusec1.Value))
            .ForMember(dest => dest.Ciiusec2, opt => opt.MapFrom(src => src.RefEmpleador.Ciiusec2.Value))
            .ForMember(dest => dest.GrupoCiiu, opt => opt.MapFrom(src => src.RefEmpleador.GrupoCiiu.Value))
            .ForMember(dest => dest.VigenciaDesde, opt => opt.MapFrom(src => src.RefEmpleador.VigenciaDesde.Value))
            .ForMember(dest => dest.VigenciaHasta, opt => opt.MapFrom(src => src.RefEmpleador.VigenciaHasta.Value))
            .ForMember(dest => dest.ContratoNro, opt => opt.MapFrom(src => src.RefEmpleador.ContratoNro.Value))
            .ForMember(dest => dest.Comentario, opt => opt.MapFrom(src => src.RefEmpleador.Comentario));

        CreateMap<RefEstablecimiento, EstablecimientoVm>()
            .ForMember(dest => dest.Localidad, opt => opt.MapFrom(src => src.SRTLocalidad.Nombre))
            .ForMember(dest => dest.Provincia, opt => opt.MapFrom(src => src.SRTLocalidad.NombreProvincia));

        CreateMap<Formulario, TipoFormularioRGRLVm>();

        CreateMap<Seccion, SeccionVm>();

        CreateMap<Cuestionario, CuestionarioVm>();

        CreateMap<RespuestaFormulario, FormularioRGRLVm>()
            .ForMember(d => d.CUIT, x => x.MapFrom(s => s.RefEstablecimiento.CUIT))
            .ForMember(d => d.Direccion, x => x.MapFrom(s => s.RefEstablecimiento != null ? $"{s.RefEstablecimiento.Numero} - {s.RefEstablecimiento.CodEstabEmpresa} - {s.RefEstablecimiento.DomicilioCalle} - {s.RefEstablecimiento.DomicilioNro} - {s.RefEstablecimiento.SRTLocalidad.Nombre ?? "Sin localidad"} - {s.RefEstablecimiento.SRTLocalidad.NombreProvincia ?? "Sin provincia"}" : string.Empty))
            .ForMember(d => d.RazonSocial, x => x.MapFrom(s => s.RefEstablecimiento.ReferenteDatos.RazonSocial))
            .ForMember(d => d.InternoFormulario, x => x.MapFrom(s => s.Formulario.Interno))
            .ForMember(d => d.InternoEstablecimiento, x => x.MapFrom(s => s.RefEstablecimiento.Interno))
            .ForMember(d => d.Estado, x => x.MapFrom(s => s.CompletadoFechaHora.HasValue ? "Confirmado" : "En proceso de carga"));

        CreateMap<FormularioRAR, FormularioRARVm>()
            .ForMember(d => d.CUIT, x => x.MapFrom(s => s.RefEstablecimiento.CUIT))
            .ForMember(d => d.EmpresaDireccion, x => x.MapFrom(s => $"{s.RefEstablecimiento.Numero} - {s.RefEstablecimiento.CodEstabEmpresa} - {s.RefEstablecimiento.DomicilioCalle} - {s.RefEstablecimiento.DomicilioNro} - {s.RefEstablecimiento.SRTLocalidad.Nombre ?? "Sin localidad"} - {s.RefEstablecimiento.SRTLocalidad.NombreProvincia ?? "Sin provincia"}"))
            .ForMember(d => d.EmpresaRazonSocial, x => x.MapFrom(s => s.RefEstablecimiento.ReferenteDatos.RazonSocial))
            .ForMember(d => d.EmpresaTelefono, x => x.MapFrom(s => s.RefEstablecimiento.ReferenteDatos.Telefonos))
            .ForMember(d => d.EmpresaContrato, x => x.MapFrom(s => s.RefEstablecimiento.ReferenteDatos.RefEmpleador.ContratoNro))
            .ForMember(d => d.InternoEstablecimiento, x => x.MapFrom(s => s.RefEstablecimiento.Interno))
            .ForMember(d => d.EstablecimientoNumero, x => x.MapFrom(s => s.RefEstablecimiento.Numero))
            .ForMember(d => d.Estado, x => x.MapFrom(s => s.FechaPresentacion.HasValue ? "Confirmado" : "En proceso de carga"));

        CreateMap<RespuestaContratista, RespuestaContratistaVm>()
            .ReverseMap();

        CreateMap<RespuestaCuestionario, RespuestaCuestionarioVm>()
            .ReverseMap();

        CreateMap<RespuestaGremio, RespuestaGremioVm>()
            .ReverseMap();

        CreateMap<RespuestaResponsable, RespuestaResponsableVm>()
            .ReverseMap();

        CreateMap<FormularioRARDetalle, FormularioRARDetalleVm>();

        CreateMap<FormularioRARDetalle, FormularioRARDetalleVm>()
            .ForMember(d => d.DescripcionAgente, x => x.MapFrom(s => s.RefAgenteCausante!.AgenteCausante));

        CreateMap<RefAgenteCausante, RefAgenteCausanteVm>();

        CreateMap<Denuncia, DenunciaVm>()
            .ForMember(s => s.DenunciaSiniestros, d => d.MapFrom(x => x.DenunciaSiniestros))
            .ForMember(s => s.Estado, d => d.MapFrom(x => x.DenunciaSiniestros.OrderBy(x => x.CreatedAt).LastOrDefault().Estado))
            .ForMember(s => s.ConIniTelefono, d => d.MapFrom(x => x.DenunciaContactoInicial.Telefono))
            .ForMember(s => s.ConIniApellidoNombres, d => d.MapFrom(x => x.DenunciaContactoInicial.ApellidoNombres))
            .ForMember(s => s.ConIniRelacionConFamiliar, d => d.MapFrom(x => x.DenunciaContactoInicial.RelacionConFamiliar))
            .ForMember(s => s.ConIniTipoDenuncia, d => d.MapFrom(x => x.DenunciaContactoInicial.TipoDenuncia))
            .ForMember(s => s.ConIniTipoSiniestro, d => d.MapFrom(x => x.DenunciaContactoInicial.TipoSiniestro))
            .ForMember(s => s.ConIniCodLocalidad, d => d.MapFrom(x => x.DenunciaContactoInicial.CodLocalidad))
            .ForMember(s => s.ConIniCodPostal, d => d.MapFrom(x => x.DenunciaContactoInicial.CodPostal))
            .ForMember(s => s.ConIniLocalidad, d => d.MapFrom(x => x.DenunciaContactoInicial.Localidad))
            .ForMember(s => s.ConIniDomicilioCalle, d => d.MapFrom(x => x.DenunciaContactoInicial.DomicilioCalle))
            .ForMember(s => s.ConIniDomicilioNumero, d => d.MapFrom(x => x.DenunciaContactoInicial.DomicilioNumero))
            .ForMember(s => s.ConIniDomicilioPiso, d => d.MapFrom(x => x.DenunciaContactoInicial.DomicilioPiso))
            .ForMember(s => s.ConIniDomicilioDepartamento, d => d.MapFrom(x => x.DenunciaContactoInicial.DomicilioDepartamento))
            .ForMember(s => s.ConIniDomicilioEntreCalle, d => d.MapFrom(x => x.DenunciaContactoInicial.DomicilioEntreCalle))
            .ForMember(s => s.ConIniDomicilioYCalle, d => d.MapFrom(x => x.DenunciaContactoInicial.DomicilioYCalle))
            .ForMember(s => s.EstTrabEstaConsciente, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.EstaConsciente))
            .ForMember(s => s.EstTrabColor, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.Color))
            .ForMember(s => s.EstTrabHabla, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.Habla))
            .ForMember(s => s.EstTrabGravedad, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.Gravedad))
            .ForMember(s => s.EstTrabRespira, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.Respira))
            .ForMember(s => s.EstTrabObservaciones, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.Observaciones))
            .ForMember(s => s.EstTrabTieneHemorragia, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.TieneHemorragia))
            .ForMember(s => s.EstTrabContextoDenuncia, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.ContextoDenuncia))
            .ForMember(s => s.EstTrabVerificaContactoInicial, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.VerificaContactoInicial))
            .ForMember(s => s.EstTrabPrestadorTraslado, d => d.MapFrom(x => x.DenunciaEstadoTrabajador.PrestadorTraslado))
            .ForMember(s => s.SiniestroFechaHora, d => d.MapFrom(x => DateTimeHelper.FromClarionDate(x.DenunciaSiniestros.FirstOrDefault().SiniestroFecha)))
            .ForMember(s => s.SiniestroTomaConocimientoFechaHora, d => d.MapFrom(x => DateTimeHelper.FromClarionDate(x.DenunciaSiniestros.FirstOrDefault().TomaConocimientoFecha)));

        CreateMap<Denuncia, DenunciaGetAllVm>()
            .ForMember(s => s.Estado, d => d.MapFrom(x => x.DenunciaSiniestros.OrderBy(x => x.UpdatedAt).LastOrDefault().Estado))
            .ForMember(s => s.EmpleadoNombre, d => d.MapFrom(x => x.AfiNombre != null ? x.AfiNombre.Trim() : string.Empty))
            .ForMember(s => s.EmpleadoCuil, d => d.MapFrom(x => x.AfiCuil))
            .ForMember(s => s.EmpleadorCUIT, d => d.MapFrom(x => x.EmpCuit))
            .ForMember(s => s.EmpleadorPoliza, d => d.MapFrom(x => x.EmpPoliza))
            .ForMember(s => s.EmpleadorRazonSocial, d => d.MapFrom(x => x.EmpRazonSocial));

        CreateMap<RefPais, PaisVm>()
            .ForMember(s => s.Codigo, d => d.MapFrom(x => x.Interno));

        CreateMap<AfiliadoDato, AfiliadoVm>();

        CreateMap<RefLocalidad, LocalidadVm>()
            .ForMember(s => s.ProvinciaDescripcion, d => d.MapFrom(x => x.SRTProvincia != null ? x.SRTProvincia.Nombre.Trim() : string.Empty));

        CreateMap<RefObraSocial, ObraSocialVm>();

        CreateMap<RefPrestador, PrestadorVm>();

        CreateMap<RefRoam, RoamVm>();

        CreateMap<EmpleadorTrabajador, EmpleadorTrabajadorVm>();

        CreateMap<DenunciaSiniestro, DenunciaSiniestroVm>()
            .ForMember(s => s.FechaHoraSiniestro, d => d.MapFrom(x => DateTimeHelper.FromClarionDateTime(x.SiniestroFecha, x.SiniestroHora)));

        CreateMap<DenunciaInstancia, DenunciaInstanciaVm>();

        CreateMap<DenunciaInstanciaImagen, DenunciaInstanciaImagenVm>()
            .ForMember(s => s.Imagen, d => d.MapFrom(x => Convert.ToBase64String(x.Imagen)));

        CreateMap<VPoliza, SRTPolizaVm>();            

        CreateMap<VComercializador, SRTComercializadorVm>()            ;

        CreateMap<SRTComercializador, SRTComercializadorVm>()
            .ForMember(n => n.ReferenteRazonSocial, x => x.MapFrom(s => s.ReferenteDatos.RazonSocial));            
            //.ForMember(n => n.ReferenteDomicilioCalle, x => x.MapFrom(s => s.ReferenteDatos != null ? s.ReferenteDatos.DomicilioCalle.Trim() : string.Empty));

        CreateMap<SRTComercializadorGOrganizador, SRTComercializadorGOrganizadorVm>();

        CreateMap<SRTComercializadorOrganizador, SRTComercializadorOrganizadorVm>()
            .ForMember(s => s.SRTComercializadorGOrganizadorInterno, x => x.MapFrom(s => s.SRTComercializadorGOrganizador.Interno))
            .ForMember(s => s.SRTComercializadorGOrganizadorDescripcion, x => x.MapFrom(s => s.SRTComercializadorGOrganizador.Descripcion));

        CreateMap<AfipTransferencia, AfipTransferenciaVm>()
            .ForMember(n => n.FechProc, x => x.MapFrom(s => DateTimeHelper.FromClarionDate(s.FechProc.Value)))
            .ForMember(n => n.FechRecaudacion, x => x.MapFrom(s => DateTimeHelper.FromClarionDate(s.FechRecaudacion.Value)));

        #endregion

        #region Commands to Models

        CreateMap<FormRGRLCreateCommand, RespuestaFormulario>();

        CreateMap<FormRGRLPatchCommand, RespuestaFormulario>();

        CreateMap<FormRGRLUpdateCommand, RespuestaFormulario>();

        CreateMap<FormRARCreateCommand, FormularioRAR>();

        CreateMap<FormRARUpdateCommand, FormularioRAR>();

        CreateMap<FormRARPatchCommand, FormularioRAR>();

        CreateMap<FormRARDetalleCreateCommand, FormularioRARDetalle>();

        CreateMap<FormRARDetalleUpdateCommand, FormularioRARDetalle>();

        CreateMap<RespuestaCuestionarioUpdateCommand, RespuestaCuestionario>();

        CreateMap<RespuestaGremioUpdateCommand, RespuestaGremio>();

        CreateMap<RespuestaContratistaUpdateCommand, RespuestaContratista>();

        CreateMap<RespuestaResponsableUpdateCommand, RespuestaResponsable>();

        CreateMap<DenunciaCreateCommand, Denuncia>();

        CreateMap<DenunciaUpdateCommand, Denuncia>();

        CreateMap<DenunciaPatchCommand, Denuncia>();

        CreateMap<DenunciaInstanciaImagenCreateCommand, DenunciaInstanciaImagen>()
            .ForMember(s => s.Imagen, opt => opt.Ignore());

        CreateMap<DenunciaInstanciaImagenCreateCommand, DenunciaInstanciaImagenVm>();

        CreateMap<DenunciaInstanciaImagenUpdateCommand, DenunciaInstanciaImagen>()
            .ForMember(s => s.Imagen, opt => opt.Ignore());

        CreateMap<DenunciaInstanciaImagenUpdateCommand, DenunciaInstanciaImagenVm>();

        CreateMap<SRTComercializadorCreateCommand, SRTComercializador>();

        CreateMap<SRTComercializadorUpdateCommand, SRTComercializador>();

        CreateMap<SRTComercializadorGOrganizadorCreateCommand, SRTComercializadorGOrganizador>();

        CreateMap<SRTComercializadorGOrganizadorUpdateCommand, SRTComercializadorGOrganizador>();

        CreateMap<SRTComercializadorOrganizadorCreateCommand, SRTComercializadorOrganizador>();

        CreateMap<SRTComercializadorOrganizadorUpdateCommand, SRTComercializadorOrganizador>();

        CreateMap<CertificadoCoberturaLog, CertificadoCoberturaLogVm>();

        #endregion

        CreateMap<EstablecimientoUpdateVms, RefEstablecimiento>()
        .ForMember(d => d.Interno, x => x.Ignore())
        .ForMember(d => d.SRTLocalidad, x => x.Ignore()) 
        .ForMember(d => d.SRTLocalidadInterno, x => x.Ignore()) 
        .ForMember(d => d.FechaBaja, x => x.Ignore()); 
    }
}
