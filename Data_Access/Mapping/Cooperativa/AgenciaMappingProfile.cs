using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class AgenciaMappingProfile : Profile
{
    public AgenciaMappingProfile()
    {
        // Data → Domain
        CreateMap<Agencium, Agencia>()
            .ConstructUsing(src => new Agencia(
                id: src.AgenciaId,
                ciudadId: src.CiudadId,
                nombre: src.AgenciaNombre,
                direccion: src.AgenciaDireccion,
                telefono: src.AgenciaTelefono,
                latitud: src.AgenciaLatitud,
                longitud: src.AgenciaLongitud
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Agencia, Agencium>()
            .ForMember(dest => dest.AgenciaId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CiudadId, opt => opt.MapFrom(src => src.CiudadId))
            .ForMember(dest => dest.AgenciaNombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.AgenciaDireccion, opt => opt.MapFrom(src => src.Direccion))
            .ForMember(dest => dest.AgenciaTelefono, opt => opt.MapFrom(src => src.Telefono))
            .ForMember(dest => dest.AgenciaLatitud, opt => opt.MapFrom(src => src.Latitud))
            .ForMember(dest => dest.AgenciaLongitud, opt => opt.MapFrom(src => src.Longitud))
            .ForMember(dest => dest.Ciudad, opt => opt.Ignore())
            .ForMember(dest => dest.Clientes, opt => opt.Ignore())
            .ForMember(dest => dest.Cuenta, opt => opt.Ignore())
            .ForMember(dest => dest.Empleados, opt => opt.Ignore())
            .ForMember(dest => dest.Transaccions, opt => opt.Ignore());
    }
}
