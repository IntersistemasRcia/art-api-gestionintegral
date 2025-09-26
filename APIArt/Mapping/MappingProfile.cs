using APIArt.core.Models;
using APIArt.core.Models.FormulariosRGRL;
using APIArt.Vms;
using AutoMapper;

namespace APIArt.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RefEmpleador, RefEmpleadorVm>()
            .ForMember(dest => dest.Nombre1, opt => opt.MapFrom(src => src.Nombre1.Trim()))
            .ForMember(dest => dest.Nombre2, opt => opt.MapFrom(src => src.Nombre2.Trim()));

        CreateMap<Formulario, FormularioVm>();

        CreateMap<Seccion, SeccionVm>();
    }
}
