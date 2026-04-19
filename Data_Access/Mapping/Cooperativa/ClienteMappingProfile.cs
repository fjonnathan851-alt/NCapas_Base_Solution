using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class ClienteMappingProfile : Profile
{
    public ClienteMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.Cliente, Domain_Layer.Cooperativa.Entities.Cliente>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.Cliente(
                personaId: src.PersonaId,
                agenciaId: src.AgenciaId,
                fechaRegistro: src.ClienteFechaRegistro,
                calificacionRiesgo: src.ClienteCalifRiesgo
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.Cliente, Data_Access_Layer.Entities.Cooperativa.Cliente>()
            .ForMember(dest => dest.PersonaId, opt => opt.MapFrom(src => src.PersonaId))
            .ForMember(dest => dest.AgenciaId, opt => opt.MapFrom(src => src.AgenciaId))
            .ForMember(dest => dest.ClienteFechaRegistro, opt => opt.MapFrom(src => src.FechaRegistro))
            .ForMember(dest => dest.ClienteCalifRiesgo, opt => opt.MapFrom(src => src.CalificacionRiesgo))
            .ForMember(dest => dest.Agencia, opt => opt.Ignore())
            .ForMember(dest => dest.Persona, opt => opt.Ignore())
            .ForMember(dest => dest.Cuenta, opt => opt.Ignore());
    }
}
