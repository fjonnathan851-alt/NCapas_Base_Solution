using AutoMapper;
using Data_Access_Layer.Entities.Cooperativa;
using Domain_Layer.Cooperativa.Entities;

namespace Data_Access.Mapping.Cooperativa;

public class TipoTransaccionMappingProfile : Profile
{
    public TipoTransaccionMappingProfile()
    {
        // Data → Domain
        CreateMap<Data_Access_Layer.Entities.Cooperativa.TipoTransaccion, Domain_Layer.Cooperativa.Entities.TipoTransaccion>()
            .ConstructUsing(src => new Domain_Layer.Cooperativa.Entities.TipoTransaccion(
                id: src.TipoTransId,
                descripcion: src.TipoTransDescripcion
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Domain → Data
        CreateMap<Domain_Layer.Cooperativa.Entities.TipoTransaccion, Data_Access_Layer.Entities.Cooperativa.TipoTransaccion>()
            .ForMember(dest => dest.TipoTransId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TipoTransDescripcion, opt => opt.MapFrom(src => src.Descripcion))
            .ForMember(dest => dest.Transaccions, opt => opt.Ignore());
    }
}
