using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class CiudadMappingProfile : Profile
{
    public CiudadMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.Ciudad, Domain_Layer.Cooperativa.Entities.Ciudad>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.Ciudad(
                id: src.CiudadId,
                nombre: src.CiudadNombre
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.Ciudad, Data_Access_Layer.Entities.Cooperativa.Ciudad>()
            .ForMember(dest => dest.CiudadId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CiudadNombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.Agencia, opt => opt.Ignore());
    }
}
