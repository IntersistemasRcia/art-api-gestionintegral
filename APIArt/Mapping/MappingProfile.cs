using APIArt.core.Models;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using AutoMapper;

namespace APIArt.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RefEmpleador, RefEmpleadorVm>()
            .ForMember(dest => dest.Nombre1, opt => opt.MapFrom(src => src.Nombre1.Trim()))
            .ForMember(dest => dest.Nombre2, opt => opt.MapFrom(src => src.Nombre2.Trim()));

        CreateMap<Formulario, TipoFormularioRGRLVm>();

        CreateMap<Seccion, SeccionVm>();

        CreateMap<Cuestionario, CuestionarioVm>();

        CreateMap<RespuestaFormulario, FormularioRGRLVm>()
            .ForMember(d => d.CUIT, x => x.MapFrom(s => s.RefEstablecimiento.Cuit))
            .ForMember(d => d.Direccion, x => x.MapFrom(s => $"{s.RefEstablecimiento.Numero} - {s.RefEstablecimiento.CodEstabEmpresa} - {s.RefEstablecimiento.DomicilioCalle} - {s.RefEstablecimiento.DomicilioNro} - {s.RefEstablecimiento.SRTocalidad.Nombre ?? "Sin localidad"} - {s.RefEstablecimiento.SRTocalidad.NombreProvincia ?? "Sin provincia"}"))
            .ForMember(d => d.RazonSocial, x => x.MapFrom(s => s.RefEstablecimiento.ReferenteDatos.RazonSocial))
            .ForMember(d => d.InternoFormulario, x => x.MapFrom(s => s.Formulario.Interno))
            .ForMember(d => d.InternoEstablecimiento, x => x.MapFrom(s => s.RefEstablecimiento.Interno))
            .ForMember(d => d.Estado, x => x.MapFrom(s => s.CompletadoFechaHora.HasValue ? "Confirmado" : "En proceso de carga"));

        CreateMap<RespuestaContratista, RespuestaContratistaVm>();

        CreateMap<RespuestaCuestionario, RespuestaCuestionarioVm>();

        CreateMap<RespuestaGremio, RespuestaGremioVm>();

        CreateMap<RespuestaResponsable, RespuestaResponsableVm>();
    }
}
